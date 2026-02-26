using MasterMindMobile.ApiClients;
using MasterMindMobile.Helpers;
using MasterMindMobile.ServiceClients;
using MasterMindMobile.ViewModels;
using MasterMindWebBrowserService.ApiClients;
using Model;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MasterMindMobile.Pages
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class GameMenuPage : ContentPage
    {
        private const int CheckInterval = 200;
        private int _queueSeconds;
        private GameMenuViewModel _vm;

        public GameMenuPage()
        {
            PageStart();
            InitializeComponent();
            
            BindingContext = _vm = new GameMenuViewModel();
        }

        #region Initialization
        protected override void OnDisappearing()
        {
            TryDequeue().ConfigureAwait(false);
            base.OnDisappearing();
        }

        public async void PageStart()
        {
            var user = await GetPlayerData();
            if (user == null)
            {
                Device.BeginInvokeOnMainThread(() =>
                    ContainerPage._navService.NavigateTo(new MainPage()));
                return;
            }

            PlayerNameLabel.Text = user.Name;

            try
            {
                var matchmakingData = await MatchmakingApiClient.Instance.GetMatchmakingData();
                _vm.IsMatchmakingActive = matchmakingData?.IsActive ?? false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error checking matchmaking status: {ex.Message}");
                _vm.IsMatchmakingActive = false;
            }


            GameLog game = await GameApiClient.Instance.GetGameAsync(user.SessionToken);

            if (game != null && !game.IsExpired())
            {
                Device.BeginInvokeOnMainThread(() =>
                    ContainerPage._navService.NavigateTo(new GamePage()));
            }
            else
            {
                await AccountServiceClient.Instance.SetIsPlayingAsync(false, user.SessionToken);
            }
        }
        #endregion

        #region Bot Gameplay
        private async void OnPlayBotClicked(object sender, EventArgs e)
        {
            ActionSection.IsVisible = false;
            QueueStatus.IsVisible = false;

            await PlayWithBot(_vm.SelectedBot);
        }

        private async Task PlayWithBot(int bot)
        {
            var player = await GetPlayerData();
            if (player == null) return;

            if (player.IsInQueue)
            {
                await TryDequeue();
                Device.BeginInvokeOnMainThread(() =>
                    ContainerPage._navService.NavigateTo(new GameMenuPage()));
                return;
            }
            if (await GameApiClient.Instance.GetGameAsync(player.SessionToken) == null)
            {
                await InitializeBotGame(player, bot);
            }
            Device.BeginInvokeOnMainThread(() =>
                ContainerPage._navService.NavigateTo(new GamePage()));
        }

        private async Task InitializeBotGame(User player, int bot)
        {
            if (bot < 1 || Constants.bots.Length < bot)
                bot = 1;
            BotModel botModel = Constants.bots[bot - 1];
            GameLog game = new GameLog(150, player, botModel, 0);

            await GameApiClient.Instance.AddGameAsync(game);

            if (await GameApiClient.Instance.GetGameAsync(player.SessionToken) == null)
            {
                ContainerPage._navService.NavigateTo(new MainPage());
                return;
            }

            player.IsPlaying = true;
            await AccountServiceClient.Instance.SetIsPlayingAsync(player.IsPlaying, player.SessionToken);
        }
        #endregion

        #region Online Play
        private async void OnPlayOnlineClicked(object sender, EventArgs e)
        {
            ActionSection.IsVisible = false;
            QueueStatus.IsVisible = true;
            UpdateQueueTimer();
            await QueueMatch(_vm.SelectedTimeControl);
        }

        private async Task QueueMatch(int timeControl = 150)
        {
            User player = await GetPlayerData();
            if (player == null)
            {
                ContainerPage._navService.NavigateTo(new MainPage());
                return;
            }

            if (player.IsPlaying)
            {
                ContainerPage._navService.NavigateTo(new GamePage());
                return;
            }

            player.TimeControl = timeControl;

            if (await MatchmakingApiClient.Instance.AddPlayerAsync(player))
            {
                player.IsInQueue = true;
                await AccountServiceClient.Instance.SetIsInQueueAsync(player.IsInQueue, player.SessionToken);
                StartQueueStatusChecking();
            }
        }

        private async void StartQueueStatusChecking()
        {
            User player = await GetPlayerData();
            if (player == null)
            {
                Device.BeginInvokeOnMainThread(() =>
                    ContainerPage._navService.NavigateTo(new MainPage()));
            }

            while (player.IsInQueue)
            {
                try
                {
                    player = await GetPlayerData();
                    if (player == null) break;

                    if (!player.IsInQueue)
                    {
                        await CheckGameStatus();
                        break;
                    }

                    var game = await GameApiClient.Instance.GetGameAsync(player.SessionToken);
                    if (game != null)
                    {
                        Device.BeginInvokeOnMainThread(() =>
                            ContainerPage._navService.NavigateTo(new GamePage()));
                        break;
                    }
                }
                catch (Exception ex)
                {
                    var errorPage = new ErrorPage("Error. Restart the app. " + ex.Message, false);
                }
                await Task.Delay(TimeSpan.FromMilliseconds(CheckInterval));
            }
        }
        #endregion

        #region Queue Management
        private async Task CheckGameStatus()
        {
            var player = await GetPlayerData();
            if (player?.IsPlaying == true && (await GameApiClient.Instance.GetGameAsync(player.SessionToken)) != null)
            {
                Device.BeginInvokeOnMainThread(() =>
                    ContainerPage._navService.NavigateTo(new GamePage()));
            }
        }

        private async void OnClickTryDequeue(object sender, EventArgs e)
        {
            await TryDequeue();
        }
        private async Task TryDequeue()
        {
            User player = await GetPlayerData();
            if (player == null)
            {
                ContainerPage._navService.NavigateTo(new MainPage());
                return;
            }

            if (!(player.IsInQueue || player.IsPlaying)) return;

            if (await MatchmakingApiClient.Instance.RemovePlayerAsync(player))
            {
                player.IsInQueue = false;
                await AccountServiceClient.Instance.SetIsInQueueAsync(player.IsInQueue, player.SessionToken);
            }

            if (await GameApiClient.Instance.GetGameAsync(player.SessionToken) != null)
            {
                Device.BeginInvokeOnMainThread(() =>
                    ContainerPage._navService.NavigateTo(new GamePage()));
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                    ContainerPage._navService.NavigateTo(new GameMenuPage()));
            }
        }
        #endregion

        #region UI Methods
        private void UpdateQueueTimer()
        {
            Device.StartTimer(TimeSpan.FromSeconds(1), () =>
            {
                if (!QueueStatus.IsVisible) return false;
                _queueSeconds++;
                Device.BeginInvokeOnMainThread(() =>
                    QueueTimer.Text = $"{_queueSeconds}s");
                return true;
            });
        }

        private void OnTimeControlSelected(object sender, EventArgs e)
        {
            if (sender is Button button && int.TryParse(button.CommandParameter?.ToString(), out int seconds))
            {
                _vm.SelectedTimeControl = seconds;
                SelectedTimeLabel.Text = $"{button.Text} (Selected)";
            }
        }

        private void OnBotSelected(object sender, EventArgs e)
        {
            if (sender is Button button && int.TryParse(button.CommandParameter?.ToString(), out int botId))
            {
                _vm.SelectedBot = botId;
                SelectedBotLabel.Text = $"{button.Text} (Selected)";
            }
        }
        #endregion

        #region Helpers
        private async Task<User> GetPlayerData() =>
            await AccountServiceClient.Instance.GetUserAsync(GlobalValues.SessionToken);

        private string FormatTime(int seconds) =>
            $"{TimeSpan.FromSeconds(seconds).TotalMinutes:0} min";

        private string GetBotName(int botId)
        {
            switch (botId)
            {
                case 1:
                    return "Martin";
                case 2:
                    return "Edwin";
                case 3:
                    return "Mittens";
                case 4:
                    return "Mysterio";
                case 5:
                    return "Alejandro";
                default:
                    return "Martin";
            }
        }
        #endregion
    }
}
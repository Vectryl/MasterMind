using MasterMindMobile.ApiClients;
using MasterMindMobile.Helpers;
using MasterMindMobile.ServiceClients;
using MasterMindMobile.ViewModels;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MasterMindMobile.Pages
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class GamePage : ContentPage
    {
        public GameLog Game { get; private set; }
        private readonly GameViewModel _vm;
        public GamePage()
        {
            InitializeComponent();

            BindingContext = _vm = new GameViewModel();
        }

        /*
        private async void OnPostPlayMoveBot()
        {
            User player = await GetPlayerData();
            if (player == null)
            {
                Device.BeginInvokeOnMainThread(() =>
                    ContainerPage._navService.NavigateTo(new MainPage()));
            }

            Game = await GameApiClient.Instance.GetGameAsync(player.SessionToken);

            if (Game == null)
            {
                Device.BeginInvokeOnMainThread(() =>
                    ContainerPage._navService.NavigateTo(new MainPage()));
            }

            GameTurn turn = CreateGameTurn(player.ID);

            if ((await GameApiClient.Instance.UpdatePlayerAsync(player.SessionToken, turn)) == "40")
                await AccountServiceClient.Instance.SetIsInQueueAsync(false, player.SessionToken);
        }

        private async void OnPostPlayMove()
        {
            User player = await GetPlayerData();

            if (player == null)
            {
                Device.BeginInvokeOnMainThread(() =>
                    ContainerPage._navService.NavigateTo(new MainPage()));
            }

            GameTurn turn = CreateGameTurn(player.ID);

            if (await GameApiClient.Instance.UpdatePlayerAsync(player.SessionToken, turn) == "40")
            {
                Game = await GameApiClient.Instance.GetGameAsync(player.SessionToken);
                await GameApiClient.Instance.EndAsync(player.SessionToken);
            }
        }

        public static int ColorToInt(string color)
        {
            var colorMap = new Dictionary<string, int>
                 {
                    { "Red", 1 },
                    { "Yellow", 2 },
                    { "Green", 3 },
                    { "Orange", 4 },
                    { "Pink", 5 },
                    { "Purple", 6 },
                    { "Blue", 7 },
                    { "White", 8 }
                };

            if (colorMap.ContainsKey(color.ToLower())) // Convert color to lowercase to handle case insensitivity
            {
                return colorMap[color.ToLower()];
            }
            // Default case if color is not in the map
            throw new ArgumentException("Invalid color", nameof(color));
        }
        public static string IntToColor(int num)
        {
            var colorMap = new Dictionary<int, string>
                 {
                    { 1, "Red" },
                    { 2, "Yellow"},
                    { 3, "Green"},
                    { 4, "Orange"},
                    { 5, "Pink"},
                    { 6, "Purple" },
                    { 7, "Blue"},
                    { 8, "White" }
                };

            if (colorMap.ContainsKey(num))
            {
                return colorMap[num];
            }
            // Default case if color is not in the map
            throw new ArgumentException("Invalid color", num.ToString());
        }

        public async Task<User> GetPlayerData()
        {
            return await AccountServiceClient.Instance.GetUserAsync(GlobalValues.SessionToken);
        }*/
    }
}
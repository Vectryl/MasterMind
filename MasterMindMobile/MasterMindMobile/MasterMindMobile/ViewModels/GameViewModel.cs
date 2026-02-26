using MasterMindMobile.ApiClients;
using MasterMindMobile.Helpers;
using MasterMindMobile.Pages;
using MasterMindMobile.ServiceClients;
using Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace MasterMindMobile.ViewModels
{
    public class GameViewModel : INotifyPropertyChanged
    {
        private volatile GameLog _game;
        private User _player;

        public ObservableCollection<Color> CurrentGuess { get; } =
            new ObservableCollection<Color>
            {
                Color.Default,
                Color.Default,
                Color.Default,
                Color.Default
            };

        public bool CanSubmit =>
            CurrentGuess.All(c => c != Color.Default) &&
            CurrentGuess.Distinct().Count() == 4;

        private bool _gameOver = false;
        public bool GameOver
        {
            get { return _gameOver; }
            set
            {
                _gameOver = value;
                OnPropertyChanged(nameof(GameOver));
            }
        }

        private string _gameResult;
        public string GameResult
        {
            get { return _gameResult; }
            set
            {
                _gameResult = value;
                OnPropertyChanged(nameof(GameResult));
            }
        }
        private string DetermineGameResult()
        {
            if (!_game.IsFinished) return string.Empty;

            if (_game.Winner == 1)
                return "Draw.";

            return _game.Winner == _player.ID ? "You Won!" : "You Lost!";
        }

        public ICommand SubmitGuessCommand { get; }
        public ICommand ForfeitCommand { get; }
        public ICommand SelectColorCommand { get; }
        public ICommand ApplyColorCommand { get; }
        public ICommand PlayAgainCommand { get; }
        public GameViewModel()
        {
            SelectColorCommand = new Command<Color>(SelectColor);
            ApplyColorCommand = new Command<string>(ApplyColorToPin);
            SubmitGuessCommand = new Command(async () => await SubmitGuess());
            ForfeitCommand = new Command(async () => await Forfeit());
            PlayAgainCommand = new Command(PlayAgain);
            ToggleOpponentSectionsCommand = new Command(() => ShowOpponentScores = !ShowOpponentScores);
            InitializeGame();
        }

        private async void InitializeGame()
        {
            _player = await AccountServiceClient.Instance.GetUserAsync(GlobalValues.SessionToken);
            _game = await GameApiClient.Instance.GetGameAsync(_player.SessionToken);

            if (_game == null) return;

            StartTimer();
            LoadExistingAttempts();
            LoadOpponentTurns();
            StartOpponentPolling();
        }

        #region Player Actions

        private void PlayAgain()
        {
            Device.BeginInvokeOnMainThread(() =>
                            ContainerPage._navService.NavigateTo(new GameMenuPage()));
        }

        private Color _selectedColor;
        public Color SelectedColor
        {
            get => _selectedColor;
            set
            {
                _selectedColor = value;
                OnPropertyChanged();
            }
        }

        private async Task SubmitGuess()
        {
            try
            {
                if (!CanSubmit) return;

                var turn = new GameTurn(
                    CurrentGuess.Select(ColorToInt).ToArray(), // Convert ObservableCollection to array
                    0, 0, "", 0, _player.ID
                );

                var result = await GameApiClient.Instance.UpdatePlayerAsync(
                    _player.SessionToken,
                    turn
                );

                Attempts.Insert(0, new Attempt
                {
                    GuessPins = CurrentGuess.ToArray(),
                    RedPins = int.Parse(result) / 10,
                    YellowPins = int.Parse(result) % 10
                });

                if (Attempts.Count < 10)
                    ResetCurrentGuess();
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                await RefreshGame();
                LoadOpponentTurns();

                if (_game.IsFinished)
                {
                    await GameApiClient.Instance.EndAsync(_player.SessionToken);
                    await AccountServiceClient.Instance.SetIsPlayingAsync(false, _player.SessionToken);

                    Device.BeginInvokeOnMainThread(() =>
                    {
                        GameResult = DetermineGameResult();
                        GameOver = true;
                    });
                }
            }
        }
        private void ResetCurrentGuess()
        {
            for (int i = 0; i < CurrentGuess.Count; i++)
            {
                CurrentGuess[i] = Color.Default;
            }
            SelectedColor = Color.Default;
            OnPropertyChanged(nameof(CanSubmit));
            OnPropertyChanged(nameof(CurrentGuess));
        }

        private void SelectColor(Color color)
        {
            SelectedColor = color;
        }
        private void ApplyColorToPin(string parameter)
        {
            if (SelectedColor == default ||
                !int.TryParse(parameter, out int pinIndex) ||
                pinIndex < 0 ||
                pinIndex >= CurrentGuess.Count)
                return;

            CurrentGuess[pinIndex] = SelectedColor;
            OnPropertyChanged(nameof(CurrentGuess));
            OnPropertyChanged(nameof(CanSubmit));
        }

        private async Task Forfeit()
        {
            if (GlobalValues.SessionToken == null)
            {
                Device.BeginInvokeOnMainThread(() =>
                    ContainerPage._navService.NavigateTo(new MainPage()));
            }

            await GameApiClient.Instance.ForfeitAsync(GlobalValues.SessionToken);
            await AccountServiceClient.Instance.SetIsPlayingAsync(false, _player.SessionToken);

            _game = await GameApiClient.Instance.GetGameAsync(GlobalValues.SessionToken);

            GameResult = DetermineGameResult();
            GameOver = true;
        }

        #endregion

        #region Player's Attempts
        public ObservableCollection<Attempt> Attempts { get; } = new ObservableCollection<Attempt>();

        private void LoadExistingAttempts()
        {
            var turns = _player.ID == _game.Player1.ID ? _game.TurnsP1.GameTurns : _game.TurnsP2.GameTurns;

            foreach (var turn in turns)
            {
                int result = int.Parse(turn.Score);

                Attempts.Add(new Attempt
                {
                    GuessPins = turn.Guess.Select(IntToColor).ToArray(),
                    RedPins = result / 10,
                    YellowPins = result % 10
                });
            }
        }

        public static int ColorToInt(Color color)
        {
            var colorMap = new Dictionary<Color, int>
                 {
                    { Color.Red, 1 },
                    { Color.Yellow, 2 },
                    { Color.Green, 3 },
                    { Color.Orange, 4 },
                    { Color.Pink, 5 },
                    { Color.Purple, 6 },
                    { Color.Blue, 7 },
                    { Color.White, 8 }
                };

            if (colorMap.ContainsKey(color)) // Convert color to lowercase to handle case insensitivity
            {
                return colorMap[color];
            }
            // Default case if color is not in the map
            throw new ArgumentException("Invalid color", nameof(color));
        }
        public static Color IntToColor(int num)
        {
            var colorMap = new Dictionary<int, Color>
                 {
                    { 1, Color.Red },
                    { 2, Color.Yellow},
                    { 3, Color.Green},
                    { 4, Color.Orange},
                    { 5, Color.Pink},
                    { 6, Color.Purple },
                    { 7, Color.Blue},
                    { 8, Color.White }
                };

            if (colorMap.ContainsKey(num))
            {
                return colorMap[num];
            }
            // Default case if color is not in the map
            throw new ArgumentException("Invalid color", num.ToString());
        }

        #endregion

        #region Opponent's Scores

        private bool _showOpponentScores = false;
        private string _opponentSectionTitle = "▲ Show Opponent's Scores";

        private ObservableCollection<OpponentTurn> _opponentTurns;
        public ObservableCollection<OpponentTurn> OpponentTurns
        {
            get => _opponentTurns;
            set
            {
                _opponentTurns = value;
                OnPropertyChanged(nameof(OpponentTurns));
                OnPropertyChanged(nameof(HasOpponentTurns));
            }
        }

        public bool HasOpponentTurns => OpponentTurns?.Any() == true;

        private int _opponentTurnCount = 0;

        private async void StartOpponentPolling()
        {
            if (Constants.IsBot(_game.Player2)) return;

            while (!_game.IsExpired() && !GameOver)
            {
                await CheckOpponentProgress();
                await Task.Delay(500);
            }
        }

        private async Task CheckOpponentProgress()
        {
            try
            {
                if (_game.IsExpired() || GameOver) return;

                _game = await GameApiClient.Instance.GetGameAsync(_player.SessionToken);
                if (_game == null || _game.GetOpponentTurns(_player) == null) return;

                else if (_game.IsFinished)
                {
                    await GameApiClient.Instance.EndAsync(_player.SessionToken);

                    await AccountServiceClient.Instance.SetIsPlayingAsync(false, _player.SessionToken);

                    Device.BeginInvokeOnMainThread(() =>
                    {
                        GameResult = DetermineGameResult();
                        GameOver = true;
                    });
                }

                var newTurns = _game.GetOpponentTurns(_player).GameTurns
                    .Skip(_opponentTurnCount)
                    .ToList();

                if (!newTurns.Any()) return;

                Device.BeginInvokeOnMainThread(() =>
                {
                    foreach (var turn in newTurns)
                    {
                        OpponentTurns.Insert(0, new OpponentTurn
                        {
                            AttemptNumber = ++_opponentTurnCount,
                            RedPins = int.Parse(turn.Score[0].ToString()),
                            YellowPins = int.Parse(turn.Score[1].ToString())
                        });
                    }
                });

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Polling error: {ex.Message}");
            }
        }

        private void LoadOpponentTurns()
        {
            var opponentTurns = _game?.GetOpponentTurns(_player)?.GameTurns;
            if (opponentTurns == null) return;

            _opponentTurnCount = opponentTurns.Count;

            var turns = opponentTurns.Select(t => new OpponentTurn
            {
                AttemptNumber = t.ID,
                RedPins = int.Parse(t.Score[0].ToString()),
                YellowPins = int.Parse(t.Score[1].ToString())
            }).Reverse();

            OpponentTurns = new ObservableCollection<OpponentTurn>(turns);
        }

        public bool ShowOpponentScores
        {
            get => _showOpponentScores;
            set
            {
                _showOpponentScores = value;
                OnPropertyChanged();
                UpdateOpponentSectionTitle();
            }
        }

        public string OpponentSectionTitle
        {
            get => _opponentSectionTitle;
            set
            {
                _opponentSectionTitle = value;
                OnPropertyChanged();
            }
        }
        public ICommand ToggleOpponentSectionsCommand { get; }
        private void UpdateOpponentSectionTitle()
        {
            OpponentSectionTitle = ShowOpponentScores ? "▼ Hide Opponent's Scores" : "▲ Show Opponent's Scores";
        }

        #endregion

        #region Timer

        private TimeSpan _remainingTime;
        private Color _timerColor = Color.Black;

        public TimeSpan RemainingTime
        {
            get => _remainingTime;
            set
            {
                _remainingTime = value;
                OnPropertyChanged();
            }
        }

        private void StartTimer()
        {
            bool timerRunning = true;

            Device.StartTimer(TimeSpan.FromMilliseconds(500), () =>
            {
                if (!timerRunning) return false;

                if (_game == null || GameOver)
                {
                    timerRunning = false;
                    return false;
                }

                var remainingMs = _game.GetRemainingMilliseconds();
                RemainingTime = TimeSpan.FromMilliseconds(Math.Max(0, remainingMs));

                if (remainingMs <= 0)
                {
                    timerRunning = false;

                    // Handle async operations without blocking
                    Task.Run(async () =>
                    {
                        await GameApiClient.Instance.FinishGameAsync(GlobalValues.SessionToken);
                        await RefreshGame();

                        await GameApiClient.Instance.EndAsync(_player.SessionToken);

                        await AccountServiceClient.Instance.SetIsPlayingAsync(false, _player.SessionToken);

                        Device.BeginInvokeOnMainThread(() =>
                        {
                            GameResult = DetermineGameResult();
                            GameOver = true;
                        });
                    });

                    return false;
                }
                return true;
            });
        }
        private async Task RefreshGame()
        {
            _game = await GameApiClient.Instance.GetGameAsync(GlobalValues.SessionToken);
        }

        #endregion

        public async Task<User> GetPlayerData()
        {
            return await AccountServiceClient.Instance.GetUserAsync(GlobalValues.SessionToken);
        }

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        #endregion
    }

    public class Attempt : INotifyPropertyChanged
    {
        private int _redPins;
        private int _yellowPins;

        public Color[] GuessPins { get; set; } = new Color[4];

        public int RedPins
        {
            get => _redPins;
            set
            {
                _redPins = value;
                OnPropertyChanged();
            }
        }

        public int YellowPins
        {
            get => _yellowPins;
            set
            {
                _yellowPins = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    public class OpponentTurn
    {
        public int AttemptNumber { get; set; }
        public int RedPins { get; set; }
        public int YellowPins { get; set; }
    }
}

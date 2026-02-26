using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using GameService.Bots;
using Model;

namespace GameService
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.Single, IncludeExceptionDetailInFaults = true)]
    public class Service : IGameService
    {
        private bool isCleanupActive = false;
        private readonly Dictionary<string, GameLog> _liveGames = new Dictionary<string, GameLog>();
        private Timer cleanupTimer;
        private readonly object lockObject = new object();
        private readonly string _hashKey;
        public readonly ViewModelServiceClient _viewModelServiceClient;
        public readonly AccountServiceClient _accountServiceClient;

        public Service(string hashKey, ViewModelServiceClient viewModelServiceClient, AccountServiceClient accountServiceClient)
        {
            _hashKey = hashKey;
            _viewModelServiceClient = viewModelServiceClient;
            _accountServiceClient = accountServiceClient;
            BotConstants.InitializePossibleCodes();
        }

        public bool ValidateHashKey(string hashKey)
        {
            if (_hashKey != hashKey)
            {
                Console.WriteLine("Access with incorrect key denied\n");
                return false;
            }
            return true;
        }

        public GameLog Get(string sessionToken, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return null; 

            string name = AccountServiceClient.Instance.GetUser(sessionToken).Name;

            return _liveGames.ContainsKey(name) ? _liveGames[name] : null;
        }

        public void Add(GameLog game, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return; 

            _liveGames[game.Player1.Name] = game;

            if (game.Player2.ID > BotConstants.LastBotId)
            {
                _liveGames[game.Player2.Name] = game;

                game.Player1.IsPlaying = true;
                game.Player2.IsPlaying = true;
                AccountServiceClient.Instance.SetIsPlaying(game.Player1.IsPlaying, game.Player1.SessionToken);
                AccountServiceClient.Instance.SetIsPlaying(game.Player2.IsPlaying, game.Player2.SessionToken);
            }
            else
            {
                string key;
                using (var sha512 = SHA512.Create())
                {
                    byte[] hashBytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(game.Player2.Name + game.Player1.Name));
                    key = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                }

                _liveGames[key] = game;
            }

            int[] secret = game.Secret.Guess; 

            // im not going to solve each game to test what happens.
            Console.WriteLine("{0} {1} {2} {3}", secret[0].ToString(), secret[1].ToString(), secret[2].ToString(), secret[3].ToString());

            StartCleanupThread();
        }

        public string UpdatePlayer(string sessionToken, GameTurn turn, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return "Unauthorized"; 
            if (!turn.IsValid) return "Invalid turn";

            User player = AccountServiceClient.Instance.GetUser(sessionToken);

            if (!_liveGames.TryGetValue(player.Name, out var game)) return "Game not found";

            lock (game)
            {
                if (game.Winner != -1) return "lose";

                if (game.IsFinished) return "";

                string score = game.UpdateTurn(turn);

                if (score == "40")
                    FinishGame(player, game, hashKey);
                else if (game.TurnsP1.GameTurns.Count == 10 && game.TurnsP2.GameTurns.Count == 10)
                    FinishGame(new Player(0, "System", 1), game, hashKey);
                else if (BotConstants.IsBot(game.GetOpponent(player)))
                    UpdateBot(game.Player2.Name + player.Name, (BotConstants.bots[game.Player2.ID - 2]).CalculateNextMove(game), hashKey);

                return score;
            }
        }

        public string UpdateBot(string name, GameTurn turn, string hashKey)
        {
            string key;
            using (var sha512 = SHA512.Create())
            {
                byte[] hashBytes = sha512.ComputeHash(Encoding.UTF8.GetBytes(name));
                key = BitConverter.ToString(hashBytes).Replace("-", "").ToLower(); 
            }

            if (!_liveGames.TryGetValue(key, out var game))
            {
                Console.WriteLine("Game not found");
                return "Game not found";
            }

            if (game.Winner != -1) return "lose";

            if (game.IsFinished) return "";

            string score = game.UpdateTurn(turn);

            if (score == "40")
                FinishGame(game.Player2, game, hashKey);
            else if (game.TurnsP1.GameTurns.Count == 10 && game.TurnsP2.GameTurns.Count == 10)
                FinishGame(new Player(0, "System", 1), game, hashKey);

            return score;
        }

        public async void FinishGame(string sessionToken, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;

            User user = AccountServiceClient.Instance.GetUser(sessionToken);

            GameLog game = _liveGames[user.Name];

            lock (game)
            {
                if (game.IsFinished) return;

                if (!game.IsExpired()) return;

                game.IsFinished = true;
            }

            game.Winner = 1;

            game.Player1.IsPlaying = false;
            if (game.Player2.ID > BotConstants.LastBotId)
            {
                game.Player2.IsPlaying = false;

                EloCalculator.UpdateElo(game.Player1, game.Player2, game.Winner, game.TimeControl);

                _viewModelServiceClient.UpdateUserElo(game.Player1, game.TimeControl);
                _viewModelServiceClient.UpdateUserElo(game.Player2, game.TimeControl);

                _accountServiceClient.UpdatePlayer(game.Player2);
            }
            _accountServiceClient.UpdatePlayer(game.Player1);

            _viewModelServiceClient.InsertGameLog(game);

            EndGame(game, hashKey);
        }
        public async void FinishGame(Player winner, GameLog game, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;

            lock (game)
            {
                if (game.IsFinished) return;
                game.IsFinished = true;
            }

            game.Winner = winner.ID;

            game.Player1.IsPlaying = false;
            if (game.Player2.ID > BotConstants.LastBotId)
            {
                game.Player2.IsPlaying = false;

                EloCalculator.UpdateElo(game.Player1, game.Player2, game.Winner, game.TimeControl);

                _viewModelServiceClient.UpdateUserElo(game.Player1, game.TimeControl);
                _viewModelServiceClient.UpdateUserElo(game.Player2, game.TimeControl);

                _accountServiceClient.UpdatePlayer(game.Player2);
            }
            _accountServiceClient.UpdatePlayer(game.Player1);

            _viewModelServiceClient.InsertGameLog(game);

            EndGame(game, hashKey);
        }

        public void End(string sessionToken, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;

            User player = AccountServiceClient.Instance.GetUser(sessionToken);

            if (player == null) return;

            player.IsPlaying = false;
            _liveGames.Remove(player.Name);
        }

        private void EndGame(GameLog game, string hashKey)
        {
            Task.Delay(1500).ContinueWith(_ =>
            {
                _liveGames.Remove(game.Player1.Name);
                if (game.Player2.ID > BotConstants.LastBotId)
                    _liveGames.Remove(game.Player2.Name);
                else
                    _liveGames.Remove(game.Player2.Name + game.Player1.Name);
            });
        }

        public void Forfeit(string sessionToken, string hashKey)
        {
            if (!ValidateHashKey(hashKey))
                return;

            User player = _accountServiceClient.GetUser(sessionToken);
            if (player == null) return;

            if (!_liveGames.TryGetValue(player.Name, out var game)) return;

            lock (game)
            {
                if (game.IsFinished)
                    return;

                User opponent = game.GetOpponent(player);

                FinishGame(opponent, game, hashKey);
            }
        }

        private void StartCleanupThread()
        {
            lock (lockObject)
            {
                if (!isCleanupActive)
                {
                    isCleanupActive = true;
                    cleanupTimer = new Timer(60000); // 1 minute
                    cleanupTimer.Elapsed += CleanupExpiredGames;
                    cleanupTimer.Start();
                }
            }
        }

        private void CleanupExpiredGames(object sender, ElapsedEventArgs e)
        {
            var now = DateTime.Now;
            foreach (var game in _liveGames.Values)
            {
                var elapsedTime = (now - game.Started).TotalSeconds;
                if (!game.IsFinished && elapsedTime >= game.TimeControl + 10)
                {
                    FinishGame(new Player(0, "System", 1), game, _hashKey);
                }
            }
            if (_liveGames.Count == 0)
            {
                isCleanupActive = false;
                cleanupTimer.Stop();
            }
        }
    }
}

using Model;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Threading;

namespace MatchmakingService
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.Single, IncludeExceptionDetailInFaults = true)]
    public class Service : IMatchmakingService
    {
        private readonly Dictionary<int, MatchmakingQueue> queues = new Dictionary<int, MatchmakingQueue>();
        private volatile bool isRunning = true;
        private readonly List<Thread> threads = new List<Thread>();
        private readonly GameServiceClient _gameServiceClient;
        private readonly AccountServiceClient _accountServiceClient;
        private readonly string _validHashKey;

        public Service() { }
        public Service(string hashKey, GameServiceClient gameServiceClient, AccountServiceClient accountServiceClient)
        {
            _gameServiceClient = gameServiceClient;
            _validHashKey = hashKey;
            _accountServiceClient = accountServiceClient;
        }

        public bool ValidateHashKey(string hashKey)
        {
            if (hashKey != _validHashKey)
            {
                Console.WriteLine("Access with incorrect key denied\n");
                return false;
            }
            return true;
        }

        public MatchmakingData GetMatchmakingData()
        {
            MatchmakingData data = new MatchmakingData();

            data.ActiveTimeControls = new List<int>();
            data.ActiveTimeControlsCategories = new List<string>();

            data.IsActive = isRunning;

            if (data.IsActive)
            {
                foreach (MatchmakingQueue queue in queues.Values)
                {
                    data.ActiveTimeControls.Add(queue.TimeControl);
                    data.ActiveTimeControlsCategories.Add(queue.TimeControlCategory);
                }
            }

            return data;
        }

        public void RegisterTimeControl(int timeControl, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;

            if (queues.ContainsKey(timeControl))
                return;

            var queue = new MatchmakingQueue(timeControl);
            queues[timeControl] = queue;

            var thread = new Thread(() => ProcessQueue(queue))
            {
                IsBackground = true
            };
            threads.Add(thread);
            thread.Start();
        }

        public void AddPlayer(User player, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;

            if (!isRunning) return;

            if (player == null) return;

            if (!queues.TryGetValue(player.TimeControl, out MatchmakingQueue queue))
            {
                Console.WriteLine($"No queue found for time control {player.TimeControl}.");
                return;
            }

            player.IsInQueue = true;
            queue.AddPlayer(player);
            AccountServiceClient.Instance.SetIsInQueue(player.IsInQueue, player.SessionToken);
        }

        public bool RemovePlayer(User player, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return false;

            if (player == null) return true;

            if (queues.TryGetValue(player.TimeControl, out var queue))
            {
                queue.RemovePlayer(player);
                _accountServiceClient.SetIsInQueue(false, player.SessionToken);
            }
            return true;
        }

        public void Start(string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;

            RegisterTimeControl(60, hashKey);
            RegisterTimeControl(150, hashKey);
            RegisterTimeControl(300, hashKey);

            isRunning = true;
        }

        public void Stop(string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;
            try
            {
                isRunning = false;
                foreach (var thread in threads)
                {
                    thread.Join();
                }
                foreach (MatchmakingQueue queue in queues.Values)
                {
                    lock (queue.lockObject)
                    {
                        queue.Clear();
                    }
                }
                threads.Clear();
                queues.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void ProcessQueue(MatchmakingQueue queue)
        {
            while (isRunning)
            {
                lock (queue)
                {
                    for (int i = 0; i < queue.PlayerCount() - 1; i++)
                    {
                        GameLog game = queue.TryMatch(i);
                        if (game != null)
                        {
                            _accountServiceClient.SetIsPlaying(game.Player1.IsPlaying, game.Player1.SessionToken);
                            _accountServiceClient.SetIsPlaying(game.Player2.IsPlaying, game.Player2.SessionToken);

                            _gameServiceClient.AddGame(game);
                        }
                    }
                }
                if (queue.PlayerCount() < 2 && queue.PlayerCount() != 1)
                    Thread.Sleep(1000);
            }
        }
    }
}

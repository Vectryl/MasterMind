using API.ServiceClients;
using Model;
using System;
using System.ServiceModel;
using System.Threading;

namespace API
{
    public class GameServiceClient : BaseServiceClient<IGameService>
    {
        private static readonly object _syncRoot = new object();
        private static Timer _resetTimer;
        private static string _lastServiceUrl;
        private static string _lastHashKey;

        public static GameServiceClient Instance { get; private set; }
        public string ServerAddress { get; private set; }

        public GameServiceClient(string serviceUrl, string serviceHashKey)
            : base(serviceUrl, serviceHashKey)
        {
            lock (_syncRoot)
            {
                Instance = this;

                // Store construction parameters for recovery
                _lastServiceUrl = serviceUrl;
                _lastHashKey = serviceHashKey;
            }

            // Initialize reset timer if not already running
            if (_resetTimer == null)
            {
                _resetTimer = new Timer(CheckAndReset, null,
                    TimeSpan.FromSeconds(30),  // Initial delay
                    TimeSpan.FromSeconds(15)); // Regular interval
            }
        }

        private static void CheckAndReset(object state)
        {
            try
            {
                lock (_syncRoot)
                {
                    if (Instance == null) return;

                    var channel = Instance.Channel as ICommunicationObject;
                    if (channel?.State == CommunicationState.Faulted)
                    {
                        Console.WriteLine("Detected faulted GameServiceClient. Resetting...");

                        Instance = new GameServiceClient(
                            _lastServiceUrl,
                            _lastHashKey);

                        Console.WriteLine("GameServiceClient has been reset");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error resetting service client: {ex.Message}");
            }
        }

        public GameLog Get(string sessionToken) => Channel.Get(sessionToken, _serviceHashKey);
        public void AddGame(GameLog game) => Channel.Add(game, _serviceHashKey);
        public string UpdatePlayer(string sessionToken, GameTurn turn) => Channel.UpdatePlayer(sessionToken, turn, _serviceHashKey);
        public void FinishGame(string sessionToken) => Channel.FinishGame(sessionToken, _serviceHashKey);
        public void End(string sessionToken) => Channel.End(sessionToken, _serviceHashKey);
        public void Forfeit(string sessionToken) => Channel.Forfeit(sessionToken, _serviceHashKey);
    }

    [ServiceContract]
    public interface IGameService
    {
        [OperationContract]
        GameLog Get(string sessionToken, string hashKey);

        [OperationContract]
        void Add(GameLog game, string hashKey);

        [OperationContract]
        string UpdatePlayer(string sessionToken, GameTurn turn, string hashKey);

        [OperationContract]
        void FinishGame(string sessionToken, string hashKey);

        [OperationContract]
        void End(string sessionToken, string hashKey);

        [OperationContract]
        void Forfeit(string sessionToken, string hashKey);
    }
}

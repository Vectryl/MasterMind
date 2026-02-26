using API.ServiceClients;
using Model;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Threading;

namespace API
{
    public class MatchmakingServiceClient : BaseServiceClient<IMatchmakingService>
    {
        private static readonly object _syncRoot = new object();
        private static Timer _resetTimer;
        private static string _lastServiceUrl;
        private static string _lastHashKey;

        public static MatchmakingServiceClient Instance { get; private set; }
        public MatchmakingServiceClient(string serviceUrl, string serviceHashKey)
            : base(serviceUrl, serviceHashKey)
        {
            lock (_syncRoot)
            {
                Instance = this;

                _lastServiceUrl = serviceUrl;
                _lastHashKey = serviceHashKey;
            }

            if (_resetTimer == null)
            {
                _resetTimer = new Timer(CheckAndReset, null,
                    TimeSpan.FromSeconds(30),  
                    TimeSpan.FromSeconds(15)); 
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
                        Console.WriteLine("Detected faulted MatchmakingServiceClient. Resetting...");

                        Instance = new MatchmakingServiceClient(
                            _lastServiceUrl,
                            _lastHashKey);

                        Console.WriteLine("MatchmakingServiceClient has been reset");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error resetting service client: {ex.Message}");
            }
        }

        public MatchmakingData GetMatchmakingData() => Channel.GetMatchmakingData();
        public void RegisterTimeControl(int timeControl) => Channel.RegisterTimeControl(timeControl, _serviceHashKey);
        public void AddPlayer(User player) => Channel.AddPlayer(player, _serviceHashKey);
        public bool RemovePlayer(User player) => Channel.RemovePlayer(player, _serviceHashKey);
        public void Start() => Channel.Start(_serviceHashKey);
        public void Stop() => Channel.Stop(_serviceHashKey);
    }


    [ServiceContract(Namespace = "http://schemas.example.com/MatchmakingService")]
    public interface IMatchmakingService
    {
        [OperationContract]
        MatchmakingData GetMatchmakingData();

        [OperationContract]
        void RegisterTimeControl(int timeControl, string hashKey);

        [OperationContract]
        void AddPlayer(User player, string hashKey);

        [OperationContract]
        bool RemovePlayer(User player, string hashKey);

        [OperationContract]
        void Start(string hashKey);

        [OperationContract]
        void Stop(string hashKey);
    }

    [DataContract(Namespace = "http://schemas.example.com/Matchmaking")]
    public class MatchmakingData
    {
        public MatchmakingData()
        {
            ActiveTimeControls = new List<int>();  // Ensure it's initialized
            ActiveTimeControlsCategories = new List<string>();
        }

        [DataMember]
        public bool IsActive { get; set; }

        [DataMember]
        public List<int> ActiveTimeControls { get; set; }

        [DataMember]
        public List<string> ActiveTimeControlsCategories { get; set; }
    }
}

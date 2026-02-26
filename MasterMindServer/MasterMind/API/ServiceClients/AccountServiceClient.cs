using System;
using System.IO;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using API.ServiceClients;
using Model;
using System.Threading;

namespace API
{
    public class AccountServiceClient : BaseServiceClient<IAccountService>
    {
        private static readonly object _syncRoot = new object();
        private static Timer _resetTimer;
        private static string _lastServiceUrl;
        private static string _lastServerAddress;
        private static string _lastHashKey;

        public static AccountServiceClient Instance { get; private set; }
        public string ServerAddress { get; private set; }

        public AccountServiceClient(string serviceUrl, string serverAddress, string serviceHashKey)
            : base(serviceUrl, serviceHashKey)
        {
            lock (_syncRoot)
            {
                ServerAddress = serverAddress;
                Instance = this;

                _lastServiceUrl = serviceUrl;
                _lastServerAddress = serverAddress;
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
                        Console.WriteLine("Detected faulted AccountServiceClient. Resetting...");

                        Instance = new AccountServiceClient(
                            _lastServiceUrl,
                            _lastServerAddress,
                            _lastHashKey);

                        Console.WriteLine("AccountServiceClient has been reset");

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error resetting service client: {ex.Message}");
            }
        }

        public Guid AddPlayer(User user) => Channel.AddPlayer(new AddUpdatePlayerRequest() { User = user, HashKey = _serviceHashKey });
        public User GetUser(string sessionToken) => Channel.GetUser(sessionToken);
        public void UpdateUser(User user) => Channel.UpdatePlayer(new AddUpdatePlayerRequest() { User = user, HashKey = _serviceHashKey });
    }


    [ServiceContract]
    public interface IAccountService
    {
        bool ValidateHashKey(string hashKey);

        [OperationContract]
        Guid AddPlayer(AddUpdatePlayerRequest request);

        [OperationContract]
        [WebGet(UriTemplate = "/GetUser/{sessionToken}", ResponseFormat = WebMessageFormat.Json)]
        User GetUser(string sessionToken);

        [OperationContract]
        void UpdatePlayer(AddUpdatePlayerRequest request);
    }

    [DataContract(Namespace = "MasterMind")]
    public class AddUpdatePlayerRequest
    {
        [DataMember]
        public User User { get; set; }
        [DataMember]
        public string HashKey { get; set; }
    }
}

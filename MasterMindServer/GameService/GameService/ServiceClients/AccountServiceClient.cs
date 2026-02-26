using System;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using Model;

namespace GameService
{
    public class AccountServiceClient : BaseServiceClient<IAccountService>
    {
        public static AccountServiceClient Instance { get; private set; }

        public AccountServiceClient(string serviceUrl, string serviceHashKey)
            : base(serviceUrl, serviceHashKey)
        {
            Instance = this;
        }

        public void UpdatePlayer(User user) {
            Channel.UpdatePlayer(new AddUpdatePlayerRequest() { User = user, HashKey = _serviceHashKey});
        }
        public void SetIsPlaying(bool isPlaying, string sessionToken)
        {
            Channel.SetIsPlaying(isPlaying, sessionToken);
        }

        public void SetIsInQueue(bool isInQueue, string sessionToken)
        {
            Channel.SetIsInQueue(isInQueue, sessionToken);
        }

        public User GetUser(string sessionToken)
        {
            return Channel.GetUser(sessionToken);
        }
    }


    [ServiceContract]
    public interface IAccountService
    {
        [OperationContract]
        [WebGet(UriTemplate = "/GetUser/{sessionToken}", ResponseFormat = WebMessageFormat.Json)]
        User GetUser(string sessionToken);

        [OperationContract]
        void UpdatePlayer(AddUpdatePlayerRequest request);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/SetIsPlaying/{sessionToken}?isPlaying={isPlaying}", ResponseFormat = WebMessageFormat.Json)]
        void SetIsPlaying(bool isPlaying, string sessionToken);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "/SetIsInQueue/{sessionToken}?isInQueue={isInQueue}", ResponseFormat = WebMessageFormat.Json)]
        void SetIsInQueue(bool isInQueue, string sessionToken);
    }
}

[DataContract(Namespace = "MasterMind")]
public class AddUpdatePlayerRequest
{
    [DataMember]
    public User User { get; set; }
    [DataMember]
    public string HashKey { get; set; }
}

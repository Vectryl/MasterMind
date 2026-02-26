using System;
using System.ServiceModel;
using System.ServiceModel.Web;
using API.ServiceClients;
using Model;

namespace MatchmakingService
{
    public class AccountServiceClient : BaseServiceClient<IAccountService>
    {
        public static AccountServiceClient Instance { get; private set; }

        public AccountServiceClient(string serviceUrl, string serviceHashKey)
            : base(serviceUrl, serviceHashKey)
        {
            Instance = this;
        }

        public void SetIsPlaying(bool isPlaying, string sessionToken)
        {
            Channel.SetIsPlaying(isPlaying, sessionToken);
        }

        public void SetIsInQueue(bool isInQueue, string sessionToken)
        {
            Channel.SetIsInQueue(isInQueue, sessionToken);
        }
    }


    [ServiceContract]
    public interface IAccountService
    {
        [OperationContract]
        void SetIsPlaying(bool isPlaying, string sessionToken);

        [OperationContract]
        void SetIsInQueue(bool isInQueue, string sessionToken);
    }
}

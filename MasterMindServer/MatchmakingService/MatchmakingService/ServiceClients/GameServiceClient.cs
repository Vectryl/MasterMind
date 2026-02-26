using System.ServiceModel;
using API.ServiceClients;
using Model;

namespace MatchmakingService
{
    public class GameServiceClient : BaseServiceClient<IGameService>
    {
        public static GameServiceClient Instance { get; private set; }

        public GameServiceClient(string serviceUrl, string serviceHashKey)
            : base(serviceUrl, serviceHashKey)
        {
            Instance = this;
        }

        // Game Service Operations
        public void AddGame(GameLog game) => Channel.Add(game, _serviceHashKey);
    }
    [ServiceContract]
    public interface IGameService
    {
        [OperationContract]
        void Add(GameLog game, string hashKey);
    }
}
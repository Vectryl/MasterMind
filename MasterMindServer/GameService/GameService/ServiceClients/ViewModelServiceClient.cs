using System;
using System.Data.SqlClient;
using System.ServiceModel;
using System.Threading.Tasks;
using Model;

namespace GameService
{

    public class ViewModelServiceClient : BaseServiceClient<IViewModelService>
    {
        public static ViewModelServiceClient Instance { get; private set; }
        public ViewModelServiceClient(string serviceUrl, string serviceHashKey)
            : base(serviceUrl, serviceHashKey)
        {
            Instance = this;
        }

        // User Service Operations
        public User GetUser(int id) => Channel.GetUser(id, _serviceHashKey);

        public User GetUserByName(string name) => Channel.GetUserByName(name, _serviceHashKey);

        public int InsertUser(User user) => Channel.InsertUser(user, _serviceHashKey);

        public int UpdateUser(User user) => Channel.UpdateUser(user, _serviceHashKey);

         public int UpdateUserElo(User player, int timeControl)
             => Channel.UpdateUserElo(player, timeControl, _serviceHashKey);

        // Game Turn Service Operations
        public int InsertGameTurn(GameTurn turn) => Channel.InsertGameTurn(turn, _serviceHashKey);

        public Task<int> InsertGameTurnAsync(GameTurn turn)
            => Channel.InsertGameTurnAsync(turn, _serviceHashKey);

        public int InsertGameTurns(GameTurnList turns, int gameLogId)
            => Channel.InsertGameTurns(turns, gameLogId, _serviceHashKey);

        public Task<int> InsertGameTurnsAsync(GameTurnList turns, int gameLogId)
            => Channel.InsertGameTurnsAsync(turns, gameLogId, _serviceHashKey);

        public Task<int> InsertGameTurnsBatchAsync(GameTurnList turns)
            => Channel.InsertGameTurnsBatchAsync(turns, _serviceHashKey);

        public GameTurnList GetGameTurnsByLogID(int gameLogID)
            => Channel.GetGameTurnsByLogID(gameLogID, _serviceHashKey);

        public GameTurn GetScrambleFromGame(int gameLogID)
            => Channel.GetScrambleFromGame(gameLogID, _serviceHashKey);

        // Game Log Service Operations
        public GameLog GetGameLog(int logId) => Channel.GetGameLog(logId, _serviceHashKey);

        public int InsertGameLog(GameLog gameLog) => Channel.InsertGameLog(gameLog, _serviceHashKey);

        public Task<int> InsertGameLogAsync(GameLog gameLog)
            => Channel.InsertGameLogAsync(gameLog, _serviceHashKey);
    }


    [ServiceContract]
    public interface IViewModelService
    {
        // User Service Operations
        [OperationContract]
        User GetUser(int id, string hashKey);

        [OperationContract]
        User GetUserByName(string name, string hashKey);

        [OperationContract]
        int InsertUser(User user, string hashKey);

        [OperationContract]
        int UpdateUser(User user, string hashKey);

        [OperationContract]
        int UpdateUserElo(User player, int timeControl, string hashKey);

        // Game Turn Service Operations
        [OperationContract]
        int InsertGameTurn(GameTurn turn, string hashKey);

        [OperationContract(Name = "InsertGameTurnAsync")]
        Task<int> InsertGameTurnAsync(GameTurn turn, string hashKey);

        [OperationContract]
        int InsertGameTurns(GameTurnList turns, int gameLogId, string hashKey);

        [OperationContract(Name = "InsertGameTurnsAsync")]
        Task<int> InsertGameTurnsAsync(GameTurnList turns, int gameLogId, string hashKey);

        [OperationContract]
        Task<int> InsertGameTurnsBatchAsync(GameTurnList turns, string hashKey);

        [OperationContract]
        GameTurnList GetGameTurnsByLogID(int gameLogID, string hashKey);

        [OperationContract]
        GameTurn GetScrambleFromGame(int gameLogID, string hashKey);

        // Game Log Service Operations
        [OperationContract]
        GameLog GetGameLog(int logId, string hashKey);

        [OperationContract]
        int InsertGameLog(GameLog gameLog, string hashKey);

        [OperationContract(Name = "InsertGameLogAsync")]
        Task<int> InsertGameLogAsync(GameLog gameLog, string hashKey);
    }
}


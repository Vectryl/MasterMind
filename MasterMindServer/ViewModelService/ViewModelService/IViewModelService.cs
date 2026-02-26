using System.Collections.Generic;
using System.ServiceModel;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Model;

namespace ViewModelService
{
    [ServiceContract]
    public interface IViewModelService
    {
        // User Service Operations
        [OperationContract]
        User GetUser(int id, string hashKey);

        [OperationContract]
        User GetUserByName(string name, string hashKey);

        [OperationContract]
        User GetUserLogin(string email, string password, string hashKey);

        [OperationContract]
        UserList GetUsersWhere(string condition, List<SimpleSqlParameter> parameters, string hashKey);

        [OperationContract]
        UserList GetUsersByRange(int startID, int endID, string hashKey);

        [OperationContract]
        int InsertUser(User user, string hashKey);

        [OperationContract]
        void InsertUsers(UserList userList, string hashKey);

        [OperationContract]
        int UpdateUser(User user, string hashKey);

        [OperationContract]
        int UpdateUserElo(User player, int timeControl, string hashKey);

        [OperationContract]
        int UpdateUsers(UserList userList, string hashKey);

        [OperationContract]
        void DeleteUser(User user, string hashKey);

        [OperationContract]
        void DeleteUsers(UserList users, string hashKey);

        // Game Turn Service Operations
        [OperationContract]
        int InsertGameTurn(GameTurn turn, string hashKey);

        [OperationContract(Name = "InsertGameTurnAsync")]
        Task<int> InsertGameTurnAsync(GameTurn turn, string hashKey);

        [OperationContract]
        int InsertGameTurns(GameTurnList turns, string hashKey);

        [OperationContract(Name = "InsertGameTurnsAsync")]
        Task<int> InsertGameTurnsAsync(GameTurnList turns, string hashKey);

        [OperationContract]
        GameTurnList GetGameTurnsByLogID(int gameLogID, string hashKey);

        [OperationContract]
        GameTurn GetScrambleFromGame(int gameLogID, string hashKey);

        [OperationContract]
        void DeleteGameTurn(GameTurn turn, string hashKey);

        [OperationContract]
        void DeleteGameTurns(GameTurnList turns, string hashKey);

        // Game Log Service Operations
        [OperationContract]
        GameLog GetGameLog(int logId, string hashKey);

        [OperationContract]
        GameLogList GetGameLogsWhere(string condition, List<SimpleSqlParameter> parameters, string hashKey);

        [OperationContract]
        GameLogList GetPreviousGames(int userID, int amount, string hashKey);

        [OperationContract]
        int InsertGameLog(GameLog gameLog, string hashKey);

        [OperationContract(Name = "InsertGameLogAsync")]
        Task<int> InsertGameLogAsync(GameLog gameLog, string hashKey);

        [OperationContract]
        int UpdateGameLogs(GameLogList gameLogList, string hashKey);

        [OperationContract]
        void DeleteGameLog(GameLog gameLog, string hashKey);

        [OperationContract]
        void DeleteGameLogs(GameLogList gameLogs, string hashKey);
    }
}

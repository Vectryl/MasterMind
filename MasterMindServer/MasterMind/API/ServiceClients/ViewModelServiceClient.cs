using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Threading.Tasks;
using API.ServiceClients;
using Microsoft.Data.SqlClient;
using Model;
using System.Threading;

namespace API
{
    public class ViewModelServiceClient : BaseServiceClient<IViewModelService>
    {
        private static readonly object _syncRoot = new object();
        private static Timer _resetTimer;
        private static string _lastServiceUrl;
        private static string _lastHashKey;

        public static ViewModelServiceClient Instance { get; private set; }
        public string ServerAddress { get; private set; }

        public ViewModelServiceClient(string serviceUrl, string serviceHashKey)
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
                        Console.WriteLine("Detected faulted ViewModelServiceClient. Resetting...");

                        Instance = new ViewModelServiceClient(
                            _lastServiceUrl,
                            _lastHashKey);

                        Console.WriteLine("ViewModelServiceClient has been reset");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error resetting service client: {ex.Message}");
            }
        }

        public User GetUser(int id) => Channel.GetUser(id, _serviceHashKey);
        public User GetUserByName(string name) => Channel.GetUserByName(name, _serviceHashKey);
        public User GetUserLogin(string email, string password) => Channel.GetUserLogin(email, password, _serviceHashKey);
        public UserList GetUsersWhere(string condition, List<SimpleSqlParameter> parameters) => Channel.GetUsersWhere(condition, parameters, _serviceHashKey);
        public UserList GetUsersByRange(int startID, int endID) => Channel.GetUsersByRange(startID, endID, _serviceHashKey);
        public int InsertUser(User user) => Channel.InsertUser(user, _serviceHashKey);
        public void InsertUsers(UserList userList) => Channel.InsertUsers(userList, _serviceHashKey);
        public int UpdateUser(User user) => Channel.UpdateUser(user, _serviceHashKey);
        public int UpdateUserElo(User player, int timeControl) => Channel.UpdateUserElo(player, timeControl, _serviceHashKey);
        public int UpdateUsers(UserList userList) => Channel.UpdateUsers(userList, _serviceHashKey);
        public void DeleteUser(User user) => Channel.DeleteUser(user, _serviceHashKey);
        public void DeleteUsers(UserList users) => Channel.DeleteUsers(users, _serviceHashKey);

        public int InsertGameTurn(GameTurn turn) => Channel.InsertGameTurn(turn, _serviceHashKey);
        public int InsertGameTurns(GameTurnList turns) => Channel.InsertGameTurns(turns, _serviceHashKey);
        public GameTurnList GetGameTurnsByLogID(int gameLogID) => Channel.GetGameTurnsByLogID(gameLogID, _serviceHashKey);
        public GameTurn GetScrambleFromGame(int gameLogID) => Channel.GetScrambleFromGame(gameLogID, _serviceHashKey);
        public void DeleteGameTurn(GameTurn turn) => Channel.DeleteGameTurn(turn, _serviceHashKey);
        public void DeleteGameTurns(GameTurnList turns) => Channel.DeleteGameTurns(turns, _serviceHashKey);

        public GameLog GetGameLog(int logId) => Channel.GetGameLog(logId, _serviceHashKey);
        public GameLogList GetGameLogsWhere(string condition, List<SimpleSqlParameter> parameters) => Channel.GetGameLogsWhere(condition, parameters, _serviceHashKey);
        public GameLogList GetPreviousGames(int userID, int amount) => Channel.GetPreviousGames(userID, amount, _serviceHashKey);
        public int InsertGameLog(GameLog gameLog) => Channel.InsertGameLog(gameLog, _serviceHashKey);
        public int UpdateGameLogs(GameLogList gameLogList) => Channel.UpdateGameLogs(gameLogList, _serviceHashKey);
        public void DeleteGameLog(GameLog gameLog) => Channel.DeleteGameLog(gameLog, _serviceHashKey);
        public void DeleteGameLogs(GameLogList gameLogs) => Channel.DeleteGameLogs(gameLogs, _serviceHashKey);
    }

    [ServiceContract]
    public interface IViewModelService
    {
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
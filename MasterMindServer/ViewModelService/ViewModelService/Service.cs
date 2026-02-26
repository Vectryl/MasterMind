using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.ServiceModel;
using System.Threading.Tasks;
using Azure.Core;
using Microsoft.Data.SqlClient;
using Model;
using ViewModel;

namespace ViewModelService
{
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.Single, IncludeExceptionDetailInFaults = true)]
    public class Service : IViewModelService
    {
        private readonly string _validHashKey;

        private readonly UserDB _userDB = UserDB.Instance;
        private readonly GameTurnDB _gameTurnDB = GameTurnDB.Instance;
        private readonly GameLogDB _gameLogDB = GameLogDB.Instance;

        public Service(string validHashKey)
        {
            _validHashKey = validHashKey;
            InitializeSystemUsers();
        }
        private void InitializeSystemUsers()
        {
            if (_userDB.GetUser("System") != null)
                return;

            UserList userList = new UserList();
            userList.Add(new User("System", "System", "", 0, 1, DateTime.Now));
            userList.Add(new User("Martin", "BotPlaceHolder1", "", 250, 2, DateTime.Now));
            userList.Add(new User("Edwin", "BotPlaceHolder2", "", 600, 3, DateTime.Now));
            userList.Add(new User("Mittens", "BotPlaceHolder3", "", 1500, 3, DateTime.Now));
            userList.Add(new User("Mysterio", "BotPlaceHolder4", "", 2750, 3, DateTime.Now));
            userList.Add(new User("Alejandro", "BotPlaceHolder5", "", 1000, 3, DateTime.Now));
            UserDB.Instance.InsertUsers(userList);
        }

        private bool ValidateHashKey(string hashKey)
        {
            if (hashKey != _validHashKey)
            {
                Console.WriteLine("Access with incorrect key denied");
                return false;
            }
            return true;
        }

        // User Service Operations
        public User GetUser(int id, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return null;
            return _userDB.GetUser(id);
        }

        public User GetUserByName(string name, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return null;
            return _userDB.GetUser(name);
        }
        public User GetUserLogin(string email, string password, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return null;
            // return _userDB.GetUser(email, password);
            User u = _userDB.GetUser(email, password);

            return u;
        }
        public UserList GetUsersWhere(string condition, List<SimpleSqlParameter> simpleParameters, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return null;

            SqlParameter[] parameters = simpleParameters.Select(p => new SqlParameter
            {
                ParameterName = p.ParameterName,
                Value = p.Value ?? DBNull.Value,
                SqlDbType = p.DbType,
                Size = p.Size
            }).ToArray();

            return _userDB.GetUsersWhere(condition, parameters);
        }
        public UserList GetUsersByRange(int startID, int endID, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return null;

            return _userDB.GetUsersByRange(startID, endID);
        }

        public int InsertUser(User user, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return 0;
            return _userDB.InsertUser(user);
        }

        public void InsertUsers(UserList userList, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;
            _userDB.InsertUsers(userList);
        }

        public int UpdateUser(User user, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return 0;
            return _userDB.UpdateUser(user);
        }

        public int UpdateUserElo(User player, int timeControl, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return 0;
            return _userDB.UpdateUserElo(player, timeControl);
        }

        public int UpdateUsers(UserList userList, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return 0;
            return _userDB.UpdateUsers(userList);
        }

        public async void DeleteUser(User user, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;
            await _userDB.DeleteUserAsync(user);
        }

        public async void DeleteUsers(UserList users, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;
            await _userDB.DeleteUsersAsync(users);
        }

        // Game Turn Service Operations
        public int InsertGameTurn(GameTurn turn, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return 0;
            return _gameTurnDB.InsertGameTurn(turn);
        }

        public Task<int> InsertGameTurnAsync(GameTurn turn, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return Task.FromResult(0);
            return _gameTurnDB.InsertGameTurnAsync(turn);
        }

        public int InsertGameTurns(GameTurnList turns, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return 0;
            return _gameTurnDB.InsertGameTurns(turns);
        }

        public Task<int> InsertGameTurnsAsync(GameTurnList turns, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return Task.FromResult(0);
            return _gameTurnDB.InsertGameTurnsAsync(turns);
        }

        public GameTurnList GetGameTurnsByLogID(int gameLogID, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return null;
            return _gameTurnDB.GetGameTurnsByLogID(gameLogID);
        }

        public GameTurn GetScrambleFromGame(int gameLogID, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return null;
            return _gameTurnDB.GetScrambleFromGame(gameLogID);
        }

        public async void DeleteGameTurn(GameTurn turn, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;
            await _gameTurnDB.DeleteGameTurnAsync(turn);
        }
        public async void DeleteGameTurns(GameTurnList turns, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;
            await _gameTurnDB.DeleteGameTurnsAsync(turns);
        }

        // Game Log Service Operations
        public GameLog GetGameLog(int logId, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return null;
            return _gameLogDB.GetGameLog(logId);
        }

        public GameLogList GetGameLogsWhere(string condition, List<SimpleSqlParameter> simpleParameters, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return null;

            SqlParameter[] parameters = simpleParameters.Select(p => new SqlParameter
            {
                ParameterName = p.ParameterName,
                Value = p.Value ?? DBNull.Value,
                SqlDbType = p.DbType,
                Size = p.Size
            }).ToArray();

            return _gameLogDB.GetGameLogsWhere(condition, parameters);
        }

        public GameLogList GetPreviousGames(int userID, int amount, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return null;
            return _gameLogDB.GetPreviousGames(userID, amount);
        }

        public int InsertGameLog(GameLog gameLog, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return 0;
            return _gameLogDB.InsertGameLog(gameLog);
        }

        public Task<int> InsertGameLogAsync(GameLog gameLog, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return Task.FromResult(0);
            return _gameLogDB.InsertGameLogAsync(gameLog);
        }

        public int UpdateGameLogs(GameLogList gameLogList, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return 0;
            return _gameLogDB.UpdateGameLogs(gameLogList);
        }

        public async void DeleteGameLog(GameLog gameLog, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;
            await _gameLogDB.DeleteGameLogAsync(gameLog);
        }

        public async void DeleteGameLogs(GameLogList gameLogs, string hashKey)
        {
            if (!ValidateHashKey(hashKey)) return;
            await _gameLogDB.DeleteGameLogsAsync(gameLogs);
        }
    }
}

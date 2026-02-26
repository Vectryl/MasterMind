using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Model;

namespace ViewModel
{
    public class GameLogDB : BaseDB<GameLog>
    {
        private static GameLogDB _instance = null;
        private static readonly object padlock = new object();

        private GameLogDB() { }

        public static GameLogDB Instance
        {
            get
            {
                lock (padlock)
                {
                    if (_instance == null)
                    {
                        _instance = new GameLogDB();
                    }
                    return _instance;
                }
            }
        }

        // Get a single GameLog by ID
        public GameLog GetGameLog(int logId)
        {
            string query = "SELECT * FROM GameLogs WHERE LogID = @LogID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@LogID", logId)
            };

            List<GameLog> gameLogs = ExecuteReader(query, parameters);
            GameLog gameLog = gameLogs.FirstOrDefault(); // Return the first match or null if none found

            if (gameLog == null)
                return null;

            GameTurnList turns = GameTurnDB.Instance.GetGameTurnsByLogID(logId);

            foreach (var turn in turns.GameTurns)
            {
                if (turn.ID == 1)
                {
                    gameLog.Secret = turn; // Assuming `gameLog.Secret` is designed to hold a single turn.
                }
                else if (turn.PlayerID == gameLog.Player1.ID)
                {
                    gameLog.TurnsP1.Add(turn); // Add turn to Player 1's turn list.
                }
                else if (turn.PlayerID == gameLog.Player2.ID)
                {
                    gameLog.TurnsP2.Add(turn); // Add turn to Player 2's turn list.
                }
            }

            return gameLog;
        }
        // Get game logs by condition, returning as GameLogList
        public GameLogList GetGameLogsWhere(string condition, SqlParameter[] parameters)
        {
            string query = $"SELECT * FROM GameLogs WHERE {condition}";
            List<GameLog> gameLogs = ExecuteReader(query, parameters); // No parameters in this case

            return new GameLogList(gameLogs);
        }
        public GameLogList GetPreviousGames(int userID, int amount = 15)
        {
            amount = Math.Min(amount, 50); // ensure a reasonable amount of matches to fetch
            string query = $"SELECT TOP {amount} LogID, TimeControl, User1ID, User2ID, Winner, CreatedAt, MatchupScore FROM GameLogs WHERE User1ID = @UserID OR User2ID = @UserID ORDER BY CreatedAt DESC;";

            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@UserID", userID)
            };

            List<GameLog> gameLogs = ExecuteReader(query, parameters); // No parameters in this case

            return new GameLogList(gameLogs);
        }

        // Insert a single GameLog into the database
        public int InsertGameLog(GameLog gameLog)
        {
            string query = @"
                SET NOCOUNT ON;
                INSERT INTO GameLogs (TimeControl, User1ID, User2ID, Winner, CreatedAt, MatchupScore) 
                VALUES (@TimeControl, @User1ID, @User2ID, @Winner, @CreatedAt, @MatchupScore);
                SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = MapModelToParameters(gameLog, false); // false since ID is auto-incremented

            int res = (int)(decimal)ExecuteScalar(query, parameters);
            gameLog.SetID(res);

            Task.WhenAll(
                GameTurnDB.Instance.InsertGameTurnAsync(gameLog.Secret),
                GameTurnDB.Instance.InsertGameTurnsAsync(gameLog.TurnsP1),
                GameTurnDB.Instance.InsertGameTurnsAsync(gameLog.TurnsP2)
            ).Wait();

            return res;
        }
        public async Task<int> InsertGameLogAsync(GameLog gameLog)
        {
            string query = @"
                INSERT INTO GameLogs (TimeControl, User1ID, User2ID, Winner, CreatedAt, MatchupScore) 
                VALUES (@TimeControl, @User1ID, @User2ID, @Winner, @CreatedAt, @MatchupScore);
                SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = MapModelToParameters(gameLog, false);

            int res = (int)(decimal)ExecuteScalar(query, parameters);
            gameLog.SetID(res);

            // Parallel inserts for related game turns
            await Task.WhenAll(
                GameTurnDB.Instance.InsertGameTurnAsync(gameLog.Secret),
                GameTurnDB.Instance.InsertGameTurnsAsync(gameLog.TurnsP1),
                GameTurnDB.Instance.InsertGameTurnsAsync(gameLog.TurnsP2)
            );

            return res;
        }

        // Update a list of game logs in the database
        public int UpdateGameLogs(GameLogList gameLogList)
        {
            int rowsAffected = 0;

            foreach (var gameLog in gameLogList.GameLogs)
            {
                string query = @"UPDATE GameLogs 
                             SET TimeControl = @TimeControl, User1ID = @User1ID, User2ID = @User2ID, Winner = @Winner 
                             WHERE LogID = @LogID";

                SqlParameter[] parameters = MapModelToParameters(gameLog, true); // true since LogID is needed for update

                //rowsAffected += ExecuteNonQuery(query, parameters);

                actions.Add(new DbAction { Query = query, Parameters = parameters });

                rowsAffected += SaveChanges();
            }

            return rowsAffected;
        }

        // Delete a game log
        public async Task DeleteGameLogAsync(GameLog gameLog)
        {
            string query = @"
                DELETE FROM GameLogs WHERE LogID = @ID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@ID", gameLog.ID)
            };

            //await ExecuteNonQueryAsync(query, parameters);

            actions.Add(new DbAction { Query = query, Parameters = parameters });

            SaveChanges();
        }
        // Delete all games in the GameLogList
        public async Task DeleteGameLogsAsync(GameLogList gameLogs)
        {
            var tasks = gameLogs.GameLogs.Select(gameLog => DeleteGameLogAsync(gameLog));
            await Task.WhenAll(tasks);
        }

        // Map GameLog model to SqlParameter array
        protected override SqlParameter[] MapModelToParameters(GameLog gameLog, bool includeId)
        {
            List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@TimeControl", gameLog.TimeControl),
            new SqlParameter("@User1ID", gameLog.Player1.ID), // Assuming Player1 and Player2 are User objects
            new SqlParameter("@User2ID", gameLog.Player2.ID),
            new SqlParameter("@Winner", gameLog.Winner),
            new SqlParameter("@CreatedAt", DateTime.Now), // Auto-generated, but can be passed in if needed
            new SqlParameter("@MatchupScore", gameLog.MatchupScore) // Auto-generated, but can be passed in if needed
        };

            if (includeId)
            {
                parameters.Add(new SqlParameter("@LogID", gameLog.ID)); // Include ID for update
            }

            return parameters.ToArray();
        }

        // Map data from SqlDataReader to a GameLog object
        protected override GameLog MapDataToModel(SqlDataReader reader)
        {
            int timeControl = Convert.ToInt32(reader["TimeControl"]);
            int user1ID = Convert.ToInt32(reader["User1ID"]);
            int user2ID = Convert.ToInt32(reader["User2ID"]);
            int winner = Convert.ToInt32(reader["Winner"]);
            int logID = Convert.ToInt32(reader["LogID"]);
            DateTime createdAt = Convert.ToDateTime(reader["CreatedAt"]);
            double matchupScore = Convert.ToDouble(reader["MatchupScore"]);


            GameTurn secret = GameTurnDB.Instance.GetScrambleFromGame(logID);

            User player1 = UserDB.Instance.GetUser(user1ID);
            User player2 = UserDB.Instance.GetUser(user2ID);

            GameLog gameLog = new GameLog(timeControl, player1, player2, logID, secret);
            gameLog.Winner = winner;
            gameLog.MatchupScore = matchupScore;
            gameLog.Started = createdAt;

            return gameLog;
        }
    }
}

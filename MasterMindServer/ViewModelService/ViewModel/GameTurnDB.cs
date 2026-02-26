using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Model;
using System.Windows.Forms;

namespace ViewModel
{
    public class GameTurnDB : BaseDB<GameTurn>
    {
        private static GameTurnDB _instance = null;
        private static readonly object padlock = new object();

        private GameTurnDB() { }

        public static GameTurnDB Instance
        {
            get
            {
                lock (padlock)
                {
                    if (_instance == null)
                    {
                        _instance = new GameTurnDB();
                    }
                    return _instance;
                }
            }
        }

        public int InsertGameTurn(GameTurn turn)
        {
            string query = "INSERT INTO Turns (GameLogID, PlayerID, TurnValue, TurnTime, Score, TurnID) " +
                           "VALUES (@GameLogID, @PlayerID, @TurnValue, @TurnTime, @Score, @TurnID)";
            SqlParameter[] parameters = MapModelToParameters(turn);

            //return ExecuteNonQuery(query, parameters);

            actions.Add(new DbAction { Query = query, Parameters = parameters });

            return SaveChanges();
        }
        public async Task<int> InsertGameTurnAsync(GameTurn turn)
        {
            string query = "INSERT INTO Turns (GameLogID, PlayerID, TurnValue, TurnTime, Score, TurnID) " +
                           "VALUES (@GameLogID, @PlayerID, @TurnValue, @TurnTime, @Score, @TurnID)";

            SqlParameter[] parameters = MapModelToParameters(turn);

            //return await ExecuteNonQueryAsync(query, parameters);

            actions.Add(new DbAction { Query = query, Parameters = parameters });

            return SaveChanges();
        }
        public int InsertGameTurns(GameTurnList turns)
        {
            int affectedRows = 0;
            foreach (var turn in turns.GameTurns)
            {
                affectedRows += InsertGameTurn(turn);
            }
            return affectedRows;
        }
        public async Task<int> InsertGameTurnsAsync(GameTurnList turns)
        {
            //var tasks = turns.GameTurns.Select(turn => InsertGameTurnAsync(turn));
            //int[] results = await Task.WhenAll(tasks);

            int res = 0;

            foreach (GameTurn turn in turns.GameTurns)
            {
                res += await InsertGameTurnAsync(turn);
            }

            return res;
        }

        // Get all game turns for a specific game log
        public GameTurnList GetGameTurnsByLogID(int gameLogID)
        {
            string query = "SELECT TurnID, GameLogID, PlayerID, TurnValue, TurnTime, Score " +
                           "FROM Turns WHERE GameLogID = @GameLogID";

            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@GameLogID", gameLogID)
            };

            List<GameTurn> turns = ExecuteReader(query, parameters);
            return new GameTurnList(turns);
        }

        // Gets the scramble of a game by a gameLogID
        public GameTurn GetScrambleFromGame(int gameLogID)
        {
            string query = "Select * From Turns Where GameLogID = @GameLogID AND PlayerID = @PlayerID AND TurnID = @TurnID";
            SqlParameter[] parameters = new SqlParameter[]
            {
            new SqlParameter("@GameLogID", gameLogID),
            new SqlParameter("@TurnID", 1),
            new SqlParameter("@PlayerID", GameTurn.SYSTEMUSERID)
            };

            List<GameTurn> turns = ExecuteReader(query, parameters);
            return turns.FirstOrDefault();
        }

        // Delete a game turn
        public async Task DeleteGameTurnAsync(GameTurn turn)
        {
            string query = @"
                DELETE FROM Turns WHERE TurnID = @TurnID AND GameLogID = @GameLogID AND PlayerID = @PlayerID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@TurnID", turn.ID),
                new SqlParameter("@GameLogID", turn.GameLogID),
                new SqlParameter("@PlayerID", turn.PlayerID)
            };

            //await ExecuteNonQueryAsync(query, parameters);

            actions.Add(new DbAction { Query = query, Parameters = parameters });

            SaveChanges();
        }
        // Delete all turns in the GameTurnList
        public async Task DeleteGameTurnsAsync(GameTurnList turns)
        {
            var tasks = turns.GameTurns.Select(turn => DeleteGameTurnAsync(turn));
            await Task.WhenAll(tasks);
        }

        // Use the existing MapModelToParameters from BaseDB
        private SqlParameter[] MapModelToParameters(GameTurn turn)
        {
            return new SqlParameter[]
            {
            new SqlParameter("@GameLogID", turn.GameLogID),
            new SqlParameter("@PlayerID", turn.PlayerID),
            new SqlParameter("@TurnID", turn.ID),
            new SqlParameter("@TurnValue", string.Join("", turn.Guess.Select(g => g.ToString()).ToArray())),  // Convert the int[] guess to a string
            new SqlParameter("@TurnTime", turn.Time),
            new SqlParameter("@Score", turn.Score)  // The Score value
            };
        }
        // Map the data from the SQL reader into a GameTurn object
        protected override GameTurn MapDataToModel(SqlDataReader reader)
        {
            int turnID = (int)reader["TurnID"];
            int gameLogID = (int)reader["GameLogID"];
            int playerID = (int)reader["PlayerID"];
            string turnValue = (string)reader["TurnValue"];
            int turnTime = (int)reader["TurnTime"];
            string score = (string)reader["Score"];

            int[] guess = Array.ConvertAll(turnValue.ToCharArray(), c => (int)char.GetNumericValue(c));

            return new GameTurn(guess, turnID, turnTime, score, gameLogID, playerID);
        }

    }
}

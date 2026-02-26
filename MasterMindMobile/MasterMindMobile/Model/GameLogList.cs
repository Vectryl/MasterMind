using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class GameLogList
    {
        private List<GameLog> _gameLogs;

        public GameLogList()
        {
            this._gameLogs = new List<GameLog>();
        }

        public GameLogList(IEnumerable<GameLog> gameLogs)
        {
            this._gameLogs = new List<GameLog>(gameLogs);
        }

        // this function will probably not be used due to the nature of the entities in this project.
        public GameLogList(IEnumerable<BaseEntity> entities)
        {
            // Initialize _users by selecting only those entities that are of type User
            this._gameLogs = entities.OfType<GameLog>().ToList();
        }

        public List<GameLog> GameLogs
        {
            get
            {
                return this._gameLogs;
            }
            set
            {
                this._gameLogs = value;
            }
        }

        public List<GameResult> ConvertToSimpleResults(int pId)
        {
            List<GameResult> results = new List<GameResult>();

            foreach(GameLog game in GameLogs)
            {
                results.Add(game.ConvertToSimpleResult(pId));
            }

            return results;
        }
    }
}
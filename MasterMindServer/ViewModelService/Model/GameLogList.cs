using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Model
{
    [DataContract]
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

        [DataMember]
        public List<GameLog> GameLogs
        {
            get { return this._gameLogs; }
            set { this._gameLogs = value; }
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Model
{
    [DataContract]
    public class GameTurnList
    {
        private List<GameTurn> _gameTurns;

        public GameTurnList()
        {
            this._gameTurns = new List<GameTurn>();
        }

        public GameTurnList(IEnumerable<GameTurn> gameTurns)
        {
            this._gameTurns = new List<GameTurn>(gameTurns);
        }

        [DataMember]
        public List<GameTurn> GameTurns
        {
            get
            {
                return _gameTurns;
            }
            set
            {
                this._gameTurns = value;
            }
        }
        public void Add(GameTurn turn)
        {
            _gameTurns.Add(turn);
        }
        internal void SetID(int id)
        {
            foreach (GameTurn turn in this._gameTurns)
                turn.GameLogID = id;
        }
    }
}

using System.Collections.Generic;
using System.Linq;

namespace Model
{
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

        // this function will probably not be used due to the nature of the entities in this project.
        public GameTurnList(IEnumerable<BaseEntity> entities)
        {
            // Initialize _users by selecting only those entities that are of type User
            this._gameTurns = entities.OfType<GameTurn>().ToList();
        }
        public int Count
        {
            get { return this._gameTurns.Count;}
        }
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

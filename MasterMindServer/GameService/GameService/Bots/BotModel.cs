using Model;
using System;
using System.Linq;

namespace GameService.Bots
{
    public abstract class BotModel : Player, IBot
    {
        protected static Random rnd = new Random();

        public BotModel(int elo, string name, int id) : base(elo, elo, elo, name, id)
        {
        }
        public virtual GameTurn CalculateNextMove(GameLog game)
        {
            return new GameTurn(GameLog.GenerateRandomArray(), 0, 1, String.Empty, 0, this._id);
        }
        public int[] GetMove(MastermindState state)
        {
            var allTurns = state.GetAllTurns();

            if (allTurns.Count == 0)
                return GameLog.GenerateRandomArray(); 


      
            if (allTurns.Count == 1)
                return GetSecondTurn(state); 



            int[][] possibleCodes = BotConstants.PossibleCodes;

            foreach (int[] code in possibleCodes)
            {
                bool isPossible = true;

                for (int i = 0; i < allTurns.Count; i++)
                {
                    if (!IsCodePossible(allTurns[i].guess, allTurns[i].feedback, code))
                    {
                        isPossible = false;
                        break;
                    }
                }

                if (isPossible)
                    return code;
            }

            return new int[] { 1, 2, 3, 4 };
        }
        public static int[] GetSecondTurn(MastermindState state)
        {
            var (prevGuess, prevFeedback) = state.GetLastTurn();

            int prevScore = prevFeedback;
            int[] prev = new int[4];

            for (int i = 0; i < prev.Length; i++)
                prev[i] = prevGuess[i];

            int[] turn = new int[4];
            int co = 0;
            for (int i = 10; i < prevScore; i += 10)
            {
                turn[co] = prev[co];
                co++;
            }

            for (int i = 0; i < prevScore % 10; i++)
            {
                if (co == 3)
                {
                    turn[co] = prev[co];
                    co++;
                }
                else
                {
                    turn[co] = prev[co];
                    co++;
                }
            }
            if (co == 4)
                return turn;

            int[] others = new int[4];
            int index = 0;
            for (int i = 1; i <= 8; i++)
            {
                if (!prev.Contains(i))
                {
                    others[index] = i;
                    index++;
                }
                if (index > others.Length - 1)
                    break;
            }

            for (; co < turn.Length; co++)
            {
                turn[co] = others[co];
            }

            return turn;
        }
        public virtual bool IsCodePossible(int[] prev, int prevScore, int[] turn)
        {
            return true;
        }
    }
}

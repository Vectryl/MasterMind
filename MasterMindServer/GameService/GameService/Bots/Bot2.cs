using Model;
using System;
using System.Linq;

namespace GameService.Bots
{
    // This Bot Can Succeed In Cracking The Code 26% of The Time.
    public class Bot2 : BotModel
    {
        public Bot2(int elo, string name, int id) : base(elo, name, id)
        {
        }

        public override GameTurn CalculateNextMove(GameLog game)
        {
            return new GameTurn(GetMove(new MastermindState(game.TurnsP2)), 0, 1, String.Empty, 0, this._id); 
        }

        public override bool IsCodePossible(int[] prev, int prevScore, int[] turn)
        {
            int[] cPrev = { prev[0], prev[1], prev[2], prev[3] };

            int red = prevScore / 10; 

            for (; red > 0; red--)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (cPrev[i] == turn[i])
                    {
                        cPrev[i] = 0;
                        break;
                    }
                }
            }
            if (red != 0)
                return false;

            int yellow = prevScore % 10; 

            for (; yellow > 0; yellow--)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (turn.Contains(cPrev[i]))
                    {
                        cPrev[i] = 0;
                        break;
                    }
                }
            }

            if (yellow != 0)
                return false;

            for (int i = 0; i < 4; i++)
            {
                if (turn.Contains(cPrev[i]))
                    return false;
            }
            return true;
        }
    }
}

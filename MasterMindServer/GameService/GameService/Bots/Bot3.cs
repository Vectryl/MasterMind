using Model;
using System;
using System.Linq;

namespace GameService.Bots
{
    public class Bot3 : BotModel
    {
        // mid player. 85% winrate.
        public Bot3(int elo, string name, int id) : base(elo, name, id)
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
            red += rnd.Next(0, 10) > 7 ? 1 : 0;
            for (int i = 0; i < 4; i++)
            {
                if (cPrev[i] == turn[i])
                {
                    cPrev[i] = 0; 
                    red--; 
                }
            }
            if (red != 0)
                return false;

            int yellow = prevScore % 10; 

            for (int i = 0; i < 4; i++)
            {
                if (turn.Contains(cPrev[i]))
                {
                    yellow--; 
                    cPrev[i] = 0; 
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

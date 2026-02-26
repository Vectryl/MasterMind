using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameService.Bots
{
    public class Bot5 : BotModel
    {
        // Cheater.
        public Bot5(int elo, string name, int id) : base(elo, name, id)
        {
        }

        public override GameTurn CalculateNextMove(GameLog game)
        {
            return new GameTurn(GetMove(new MastermindState(game.TurnsP2, game.TurnsP1)), 0, 1, String.Empty, 0, this._id); 
        }

        public override bool IsCodePossible(int[] prev, int prevScore, int[] turn)
        {
            int[] cPrev = { prev[0], prev[1], prev[2], prev[3] };

            int red = prevScore / 10; 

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

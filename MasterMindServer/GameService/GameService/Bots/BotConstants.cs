using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameService.Bots
{
    class BotConstants
    {
        public static int LastBotId = 6;
        public static readonly BotModel[] bots = {
            new Bot1(250, "Martin", 2),
            new Bot2(600, "Edwin", 3),
            new Bot3(1500, "Mittens", 4),
            new Bot4(2750, "Mysterio", 5),
            new Bot5(3500, "Alejandro", 6)
        };
        public static int[][] PossibleCodes;
        public static bool IsBot(Player p)
        {
            return p.ID <= LastBotId;
        }

        public static void InitializePossibleCodes()
        {
            List<int[]> codes = new List<int[]>();
            var colors = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

            // Generate permutations of 4 numbers out of 8 without repetition
            var permutedCodes = GetPermutations(colors, 4);

            foreach (var code in permutedCodes)
            {
                codes.Add(code.ToArray());
            }

            PossibleCodes = codes.ToArray();
        }
        private static IEnumerable<IEnumerable<T>> GetPermutations<T>(List<T> list, int length)
        {
            if (length == 1) return list.Select(t => new T[] { t });

            return GetPermutations(list, length - 1)
                .SelectMany(t => list.Where(e => !t.Contains(e)),
                            (t, e) => t.Concat(new T[] { e }));
        }
    }
}

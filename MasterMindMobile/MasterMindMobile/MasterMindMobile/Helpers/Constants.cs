using Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MasterMindMobile.Helpers
{
    public class Constants
    {
        public static int LastBotId = 6;
        public static readonly BotModel[] bots = {
            new BotModel(250, "Martin", 2),
            new BotModel(600, "Edwin", 3),
            new BotModel(1500, "Mittens", 4),
            new BotModel(2750, "Mysterio", 5),
            new BotModel(3500, "Alejandro", 6)
        };

        public static bool IsBot(Player p)
        {
            return p.ID <= LastBotId;
        }
    }

    public class BotModel : Player
    {
        public BotModel(int elo, string name, int id) : base(elo, elo, elo, name, id)
        {
        }
    }
}

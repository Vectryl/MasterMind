using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace MatchmakingService
{

    internal class MatchmakingQueue
    {
        private const int BASEELODIFFERENCETHRESHOLD = 150; 
        private const int MAXELODIFFERENCE = 500; 
        private const int WAITINGTIMETOLERANCEFACTOR = 70; 
        private const int MAXWAITINGTIMEWEIGHT = 300; 

        public int TimeControl { get; private set; }
        public string TimeControlCategory { get; private set; }
        private List<User> players = new List<User>();
        public readonly object lockObject = new object();

        public MatchmakingQueue(int timeControl)
        {
            TimeControl = timeControl;
            TimeControlCategory = EloCalculator.DetermineTimeControl(this.TimeControl);
        }

        public void AddPlayer(User player)
        {
            lock (lockObject)
            {
                if (players?.Any(p => p.ID == player.ID) ?? false)
                    return;

                int index = players.BinarySearch(player, new EloComparer());

                if (index < 0)
                {
                    index = ~index; 
                }

                players.Insert(index, player);
            }
        }
        public void RemovePlayer(User player)
        {
            lock (lockObject)
            {
                players.Remove(player);
            }
        }

        public GameLog TryMatch(int id)
        {
            lock (lockObject)
            {
                if (players.Count < id + 2)
                    return null;

                User p1 = players[id];
                User p2 = players[id + 1];

                if (!p1.IsInQueue)
                {
                    players.Remove(p1);
                    return null;
                }
                if (!p2.IsInQueue)
                {
                    players.Remove(p2);
                    return null;
                }

                if (!IsGoodMatchup(p1, p2))
                    return null;

                players.RemoveAt(id);
                players.RemoveAt(id);

                p1.IsPlaying = true;
                p2.IsPlaying = true;

                GameLog game = new GameLog(this.TimeControl, p1, p2, 0);
                game.MatchupScore = ScoreMatch(p1, p2);
                return game;
            }
        }

        private bool IsGoodMatchup(Player p1, Player p2)
        {
            int p1Elo = EloCalculator.GetEloByTimeControl(p1, TimeControlCategory), p2Elo = EloCalculator.GetEloByTimeControl(p1, TimeControlCategory);

            int eloDifference = Math.Abs(p1Elo - p2Elo);
            if (eloDifference > MAXELODIFFERENCE) return false;

            if (eloDifference <= BASEELODIFFERENCETHRESHOLD) return true;

            int extraTolerance = CalculateExtraTolerance(p1, p2);
            int adjustedThreshold = BASEELODIFFERENCETHRESHOLD + extraTolerance;

            return eloDifference <= adjustedThreshold;
        }

        public double ScoreMatch(Player p1, Player p2)
        {
            int p1Elo = EloCalculator.GetEloByTimeControl(p1, TimeControlCategory), p2Elo = EloCalculator.GetEloByTimeControl(p2, TimeControlCategory);

            int eloDifference = Math.Abs(p1Elo - p2Elo);
            int extraTolerance = CalculateExtraTolerance(p1, p2);
            int adjustedThreshold = BASEELODIFFERENCETHRESHOLD + extraTolerance;

            double score = 1 - (double)Math.Max(eloDifference - adjustedThreshold, 0) / BASEELODIFFERENCETHRESHOLD;
            return Math.Max(Math.Min(score, 1), 0); 
        }
        private static int CalculateExtraTolerance(Player p1, Player p2)
        {
            int waitingTimeP1 = (int)(DateTime.Now - p1.StartedWaiting).TotalSeconds;
            int waitingTimeP2 = (int)(DateTime.Now - p2.StartedWaiting).TotalSeconds;
            int totalWaitingTime = waitingTimeP1 + waitingTimeP2;

            return Math.Min(totalWaitingTime, MAXWAITINGTIMEWEIGHT) / 60 * WAITINGTIMETOLERANCEFACTOR;
        }

        public void Clear()
        {
            foreach (User p in players)
            {
                RemovePlayer(p);
                AccountServiceClient.Instance.SetIsInQueue(false, p.SessionToken);
            }
        }
        public int PlayerCount()
        {
            lock (lockObject)
            {
                return players.Count;
            }
        }
        private class EloComparer : IComparer<User>
        {
            public int Compare(User p1, User p2)
            {
                string timeControlCategory = EloCalculator.DetermineTimeControl(p1.TimeControl);
                int p1Elo = EloCalculator.GetEloByTimeControl(p1, timeControlCategory), p2Elo = EloCalculator.GetEloByTimeControl(p2, timeControlCategory);
                return p1Elo.CompareTo(p2Elo);
            }
        }
    }
}

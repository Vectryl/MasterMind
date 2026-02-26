using System;
using Model;

namespace MatchmakingService
{
    public class EloCalculator
    {
        private const int KFactor = 16; // Typical K-factor used in Elo calculations

        /// <summary>
        /// Updates the Elo ratings of two players based on the result of a match.
        /// </summary>
        /// <param name="player1">The first player.</param>
        /// <param name="player2">The second player.</param>
        /// <param name="result">The ID of the winning player or 1 for a draw.</param>
        /// <param name="timeControl">The time control of the game: 1 for Bullet, 2 for Blitz, 3 for Rapid.</param>
        public static void UpdateElo(Player player1, Player player2, int result, int timeControl)
        {
            string timeControlCategory = DetermineTimeControl(timeControl);

            // Determine actual scores based on the result
            double actual1, actual2;

            if (result == 1)
            {
                actual1 = 0.5;
                actual2 = 0.5;
            } // Draw
            else if (result == player1.ID)
            {
                actual1 = 1;
                actual2 = 0;
            } // Player1 wins
            else if (result == player2.ID)
            {
                actual1 = 0;
                actual2 = 1;
            } // Player2 wins
            else
            {
                Console.WriteLine("Invalid result value. Must be 1 for draw or a valid player ID.");
                return;
            } // wtf

            // Get Elo ratings based on the time control
            int elo1 = GetEloByTimeControl(player1, timeControlCategory);
            int elo2 = GetEloByTimeControl(player2, timeControlCategory);

            // Calculate the expected scores
            double expected1 = 1 / (1 + Math.Pow(10, (elo2 - elo1) / 400.0));
            double expected2 = 1 / (1 + Math.Pow(10, (elo1 - elo2) / 400.0));

            // Calculate Elo deltas
            int delta1 = (int)Math.Round(KFactor * (actual1 - expected1));
            int delta2 = (int)Math.Round(KFactor * (actual2 - expected2));

            // Update Elo ratings
            UpdateEloByTimeControl(player1, delta1, timeControlCategory);
            UpdateEloByTimeControl(player2, delta2, timeControlCategory);
        }

        /// <summary>
        /// Gets the Elo rating for the given time control.
        /// </summary>
        public static int GetEloByTimeControl(Player player, string timeControl)
        {
            switch (timeControl)
            {
                case "bullet":
                    return player.BulletElo;// Bullet
                case "blitz":
                    return player.BlitzElo;// Blitz
                case "rapid":
                    return player.RapidElo;  // Rapid
                default:
                    throw new ArgumentException("Invalid time control. Must be 1 (Bullet), 2 (Blitz), or 3 (Rapid).");
            };
        }

        /// <summary>
        /// Updates the Elo rating for the given time control.
        /// </summary>
        public static void UpdateEloByTimeControl(Player player, int delta, string timeControl)
        {
            switch (timeControl)
            {
                case "bullet":
                    player.BulletElo += delta;
                    break;
                case "blitz":
                    player.BlitzElo += delta;
                    break;
                case "rapid":
                    player.RapidElo += delta;
                    break;
                default:
                    throw new ArgumentException("Invalid time control. Must be 1 (Bullet), 2 (Blitz), or 3 (Rapid).");
            }
        }
        public static string DetermineTimeControl(int timeControl)
        {
            if (timeControl <= 120)
            {
                return "bullet";
            }
            else if (timeControl < 300)
            {
                return "blitz";
            }
            else
            {
                return "rapid";
            }
        }
    }
}

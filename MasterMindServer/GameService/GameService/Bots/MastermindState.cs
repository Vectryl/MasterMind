using Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameService.Bots
{
    public class MastermindState
    {
        // Store the turns in a GameTurnList
        private GameTurnList _botTurns;
        private GameTurnList _userTurns;

        public MastermindState(GameTurnList botTurns)
        {
            _botTurns = botTurns;
        }
        public MastermindState(GameTurnList botTurns, GameTurnList userTurns)
        {
            _botTurns = botTurns;
            _userTurns = userTurns;
        }

        // Get the most recent turn's guess and feedback
        public (int[] lastGuess, int lastFeedback) GetLastTurn()
        {
            if (_botTurns.Count == 0 && _userTurns.Count == 0)
                throw new InvalidOperationException("No turns available.");

            // Get the most recent GameTurn
            var lastTurn = _botTurns.Count == 0 ? _userTurns.GameTurns.Last() : _botTurns.GameTurns.Last();
            int[] lastGuess = lastTurn.Guess;
            int lastFeedback = int.Parse(lastTurn.Score);
            return (lastGuess, lastFeedback);
        }

        // Get all guesses and feedbacks as a list of tuples
        public List<(int[] guess, int feedback)> GetAllTurns()
        {
            List<(int[] guess, int feedback)> turns = new List<(int[] guess, int feedback)>();

            foreach (var turn in _botTurns.GameTurns)
            {
                int[] guess = turn.Guess;
                int feedback = int.Parse(turn.Score);
                turns.Add((guess, feedback));
            }

            if (_userTurns == null)
                return turns;

            foreach (var turn in _userTurns.GameTurns)
            {
                int[] guess = turn.Guess;
                int feedback = int.Parse(turn.Score);
                turns.Add((guess, feedback));
            }

            return turns;
        }
    }
}

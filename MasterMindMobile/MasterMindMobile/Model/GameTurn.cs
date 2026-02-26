using System.Linq.Expressions;
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class GameTurn : BaseEntity
    {
        public static readonly int SYSTEMUSERID = 1;
        private int[] _guess;
        private int _time;
        private string _score;
        private int _gameLogID;
        private int _playerID;

        public GameTurn() : base() { }
        public GameTurn(int[] guess, int id, int time, string score, int gameLogID, int playerID) : base(id)
        {
            this._guess = new int[] { guess[0], guess[1], guess[2], guess[3] };
            this._time = time;
            this._score = score;
            this._gameLogID = gameLogID;
            this._playerID = playerID;
        }
        public GameTurn(int guess, int gameLogID) : base(1) // turn id of the game's scramble is 1
        {
            this._guess = new int[4];
            for (int i = 0; guess > 0; guess /= 10, i++)
                this._guess[i] = guess % 10;
            this._time = -1;
            this._score = "40";
            this._gameLogID = gameLogID;
            this._playerID = SYSTEMUSERID;
        }

        public int[] Guess
        {
            get
            {
                if (_guess== null)
                    return new int[4];
                return new int[] { _guess[0], _guess[1], _guess[2], _guess[3] };
            }
            set
            {
                this._guess = value;
            }
        }
        public int Time
        {
            get { return _time; }
            set { _time = value; }
        }
        public string Score
        {
            get
            {
                return _score;
            }
            set
            {
                this._score = value; 
            }
        }
        public int GameLogID
        {
            get { return this._gameLogID; }
            set
            {
                if (this.GameLogID != 0)
                    return;
                this._gameLogID = value;
            }
        }
        public int PlayerID
        {
            get { return this._playerID; }
            set { this._playerID = value; }
        }
        public string ScoreTurn(GameTurn other)
        {
            int red = 0;
            int yellow = 0;
            for (int i = 0; i < 4; i++)
            {
                if (this._guess[i] == other._guess[i])
                    red++;
                else if (other._guess.Contains(this._guess[i]))
                    yellow++;
            }
            string score = this._score = red + "" + yellow;
            return score;
        }
        public bool Equals(GameTurn other)
        {
            return this._guess.SequenceEqual(other._guess);
        }
    }
}

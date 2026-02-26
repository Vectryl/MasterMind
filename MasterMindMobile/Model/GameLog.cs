using System;
using System.Runtime.Serialization;
using System.Collections.Generic;
using System.Linq;

namespace Model
{
    [DataContract]
    public class GameLog : BaseEntity
    {
        private int _timeControl;
        private User _player1;
        private User _player2;
        private GameTurnList _turnsP1;
        private GameTurnList _turnsP2;
        private DateTime _lastPlayedP1;
        private DateTime _lastPlayedP2;
        private GameTurn _secret;
        private int _winner;
        private DateTime _started;
        private volatile bool _isFinished = false;
        private double _matchupScore = 0;

        public GameLog() : base() { }
        public GameLog(int timeControl, User player1, User player2, int id, GameTurn secret) : base(id)
        {
            this._timeControl = timeControl;
            this._player1 = player1;
            this._player2 = player2;
            this._turnsP1 = new GameTurnList();
            this._turnsP2 = new GameTurnList();
            this._winner = 0;
            this._secret = secret;
            _started = DateTime.Now;
        }

        public GameLog(int timeControl, User player1, User player2, int id) : base(id)
        {
            this._timeControl = timeControl;
            this._player1 = player1;
            this._player2 = player2;
            this._turnsP1 = new GameTurnList();
            this._turnsP2 = new GameTurnList();
            this._winner = -1;
            this._secret = InitializeSecret();
            _started = DateTime.Now;
            _lastPlayedP1 = _started;
            _lastPlayedP2 = _started;
        }

        [DataMember]
        public int TimeControl
        {
            get { return _timeControl; }
            set { _timeControl = value; }
        }

        [DataMember]
        public User Player1
        {
            get { return _player1; }
            set { _player1 = value; }
        }

        [DataMember]
        public User Player2
        {
            get { return _player2; }
            set { _player2 = value; }
        }

        [DataMember]
        public GameTurnList TurnsP1
        {
            set { _turnsP1 = value; }
            get { return _turnsP1; }
        }

        [DataMember]
        public GameTurnList TurnsP2
        {
            set { _turnsP2 = value; }
            get { return _turnsP2; }
        }

        [DataMember]
        public int Winner
        {
            get { return this._winner; }
            set { this._winner = value; }
        }

        [DataMember]
        public GameTurn Secret
        {
            get { return this._secret; }
            set { this._secret = value; }
        }

        [DataMember]
        public DateTime Started
        {
            set { _started = value; }
            get { return this._started; }
        }

        [DataMember]
        public bool IsFinished
        {
            get { return this._isFinished; }
            set { this._isFinished = value; }
        }

        [DataMember]
        public double MatchupScore
        {
            get { return this._matchupScore; }
            set { this._matchupScore = value; }
        }

        [DataMember]
        public int TotalTurns { get; set; }

        [DataMember]
        public DateTime LastPlayedP1 { get { return _lastPlayedP1; } set { _lastPlayedP1 = value; } }
        [DataMember]
        public DateTime LastPlayedP2 { get { return _lastPlayedP2; } set { _lastPlayedP2 = value; }}

        public bool IsExpired()
        {
            var now = DateTime.Now;
            var elapsedTime = (now - this.Started).TotalMilliseconds;
            return this._isFinished || elapsedTime >= this._timeControl * 1000;
        }

        private GameTurn InitializeSecret()
        {
            int[] secret = GenerateRandomArray();
            return new GameTurn(secret, 0, -1, "40", 0, 1);
        }

        public static int[] GenerateRandomArray()
        {
            Random random = new Random();
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

            for (int i = numbers.Count - 1; i > 0; i--)
            {
                int j = random.Next(0, i + 1);
                int temp = numbers[i];
                numbers[i] = numbers[j];
                numbers[j] = temp;
            }

            return numbers.GetRange(0, 4).ToArray();
        }

        public Player GetOpponent(Player player)
        {
            if (player.ID == this._player1.ID)
                return this._player2;
            return this._player1;
        }

        public GameTurn GetOpponentTurn(Player player)
        {
            try
            {
                if (player.ID == this._player1.ID)
                    return this._turnsP2.GameTurns.Last();
                return this._turnsP1.GameTurns.Last();
            }
            catch
            {
                return null;
            }
        }

        public void SetID(int id)
        {
            if (this.ID != 0)
                return;
            this._id = id;
            this._secret.GameLogID = id;
            this._turnsP1.SetID(id);
            this._turnsP2.SetID(id);
        }

        public string UpdateTurn(GameTurn turn)
        {
            if (_winner != -1)
                return turn.ScoreTurn(_secret);

            string score = turn.ScoreTurn(_secret);

            if (turn.PlayerID == Player1.ID)
            {
                if (IsTurnLimitReached(TurnsP1))
                    return "";
                TotalTurns++;
                UpdatePlayerTurn(turn, TurnsP1, ref _lastPlayedP1);
            }
            else if (turn.PlayerID == Player2.ID)
            {
                if (IsTurnLimitReached(TurnsP2))
                    return "";
                TotalTurns++;
                UpdatePlayerTurn(turn, TurnsP2, ref _lastPlayedP2);
            }
            else
            {
                throw new Exception("Unexpected player ID. Unknown turn player.");
            }
            return score;
        }

        private bool IsTurnLimitReached(GameTurnList turns)
        {
            return turns.GameTurns.Count >= 10;
        }

        private void UpdatePlayerTurn(GameTurn turn, GameTurnList playerTurns, ref DateTime lastPlayedTime)
        {
            turn.ID = playerTurns.GameTurns.Count + 1;
            playerTurns.GameTurns.Add(turn);
            turn.Time = TimeDifference(DateTime.Now, lastPlayedTime);
            lastPlayedTime = DateTime.Now;
        }

        private int TimeDifference(DateTime time1, DateTime time2)
        {
            Console.WriteLine($"");
            TimeSpan difference = time1 - time2;
            return (int)(difference.TotalMilliseconds / 100);
        }
    }
}

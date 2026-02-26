using System;
using System.Runtime.Serialization;

namespace Model
{
    [DataContract] 
    [KnownType(typeof(User))]
    public class Player : BaseEntity
    {
        private int _bulletElo;
        private int _blitzElo;
        private int _rapidElo;
        private string _name;

        public Player() : base() { }
        public Player(int bulletElo, int blitzElo, int rapidElo, string name, int id) : base(id)
        {
            this._bulletElo = bulletElo;
            this._blitzElo = blitzElo;
            this._rapidElo = rapidElo;
            this._name = name;
        }

        public Player(int elo, string name, int id) : base(id)
        {
            this._bulletElo = elo;
            this._blitzElo = elo;
            this._rapidElo = elo;
            this._name = name;
        }

        [DataMember]  // Mark the properties as serializable
        public int BulletElo
        {
            get { return this._bulletElo; }
            set { this._bulletElo = value; }
        }

        [DataMember]
        public int BlitzElo
        {
            get { return this._blitzElo; }
            set { this._blitzElo = value; }
        }

        [DataMember]
        public int RapidElo
        {
            get { return this._rapidElo; }
            set { this._rapidElo = value; }
        }

        [DataMember]
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        [DataMember]  // Serialize TimeControl
        public int TimeControl { get; set; }

        [DataMember]  // Serialize StartedWaiting
        public DateTime StartedWaiting { get; set; }

        [DataMember]  // Serialize IsInQueue
        public bool IsInQueue { get; set; }

        [DataMember]  // Serialize IsPlaying
        public bool IsPlaying { get; set; }

        public void UpdateElo(int delta, string timeControl)
        {
            switch (timeControl.ToLower())
            {
                case "bullet":
                    _bulletElo += delta;
                    break;
                case "blitz":
                    _blitzElo += delta;
                    break;
                case "rapid":
                    _rapidElo += delta;
                    break;
                default:
                    throw new ArgumentException("Invalid time control");
            }
        }

        public override bool Equals(object obj)
        {
            return obj is Player player && player.ID == this._id;
        }
    }
}


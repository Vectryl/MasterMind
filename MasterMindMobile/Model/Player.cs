using System;
using System.Runtime.Serialization;

namespace Model
{
    [DataContract]
    public class Player : BaseEntity
    {
        private int _bulletElo;
        private int _blitzElo;
        private int _rapidElo;
        private string _name;

        public Player() : base() { }
        // Constructor to initialize Player with ID, Elo, Bullet Elo, Blitz Elo, Rapid Elo, and Name
        public Player(int bulletElo, int blitzElo, int rapidElo, string name, int id) : base(id)
        {
            BulletElo = bulletElo;
            BlitzElo = blitzElo;
            RapidElo = rapidElo;
            Name = name;
        }
        public Player(int elo, string name, int id) : base(id)
        {
            BulletElo = elo;
            BlitzElo = elo;
            RapidElo = elo;
            Name = name;
        }

        [DataMember]
        public int BulletElo
        {
            get { return _bulletElo; }
            set { _bulletElo = value; }
        }

        [DataMember]
        public int BlitzElo
        {
            get { return _blitzElo; }
            set { _blitzElo = value; }
        }

        [DataMember]
        public int RapidElo
        {
            get { return _rapidElo; }
            set { _rapidElo = value; }
        }

        [DataMember]
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        [DataMember]
        public int TimeControl
        {
            get;
            set;
        }

        [DataMember]
        public DateTime StartedWaiting
        {
            get;
            set;
        }

        [DataMember]
        public bool IsInQueue
        {
            get;
            set;
        }

        [DataMember]
        public bool IsPlaying
        {
            get;
            set;
        }
    }
}

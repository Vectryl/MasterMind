using System;
using System.Runtime.Serialization;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Model
{
    [DataContract]
    public class Player : BaseEntity, INotifyPropertyChanged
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

        [DataMember]
        public int BulletElo
        {
            get
            {
                return this._bulletElo;
            }
            set
            {
                this._bulletElo = value;
            }
        }

        [DataMember]
        public int BlitzElo
        {
            get
            {
                return this._blitzElo;
            }
            set
            {
                this._blitzElo = value;
            }
        }

        [DataMember]
        public int RapidElo
        {
            get
            {
                return this._rapidElo;
            }
            set
            {
                this._rapidElo = value;
            }
        }

        [DataMember]
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                this._name = value;
                OnPropertyChanged();
            }
        }

        [DataMember]
        public int TimeControl { get; set; }

        [DataMember]
        public DateTime StartedWaiting { get; set; }

        [DataMember]
        public bool IsInQueue { get; set; }

        [DataMember]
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

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

using System.Collections.Generic;
using System.Linq;
using System;

using System.Runtime.Serialization;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Model
{
    [DataContract]
    public class User : Player
    {
        private string _email;
        private string _password;
        private DateTime _createdAt;

        public User() : base()
        {

        }
        public User(string name, string email, string password, int bulletElo, int blitzElo, int rapidElo, int id, DateTime createdAt) : base(bulletElo, blitzElo, rapidElo, name, id)
        {
            this._email = email;
            this._password = password;
            this._createdAt = createdAt;
        }
        public User(string name, string email, string password, int elo, int id, DateTime createdAt) : base(elo, name, id)
        {
            this._email = email;
            this._password = password;
            this._createdAt = createdAt;
        }
        public User(string name, string email, string password, int elo, int id) : base(elo, name, id)
        {
            this._email = email;
            this._password = password;
            this._createdAt = DateTime.Now;
        }

        [DataMember]
        public string Email
        {
            get
            {
                return _email;
            }
            set
            {
                this._email = value;
                OnPropertyChanged();
            }
        }

        [DataMember]
        public string Password
        {
            get
            {
                return _password;
            }
            set
            {
                this._password = value;
            }
        }

        public void SetID(int id)
        {
            if (this.ID != 0)
                return;
            this._id = id;
        }

        [DataMember]
        public DateTime CreatedAt
        {
            get
            {
                return _createdAt;
            }
            set
            {
                this._createdAt = value;
                OnPropertyChanged();
            }
        }

        [DataMember]
        public DateTime LastContact
        {
            get;
            set;
        }

        [DataMember]
        public string SessionToken
        {
            get;
            set;
        }

        [DataMember]
        public bool IsAdmin
        {
            get;
            set;
        }
    }
}

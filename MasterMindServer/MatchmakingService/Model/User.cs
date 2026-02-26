using System;
using System.Runtime.Serialization;

namespace Model
{
    [DataContract]
    public class User : Player
    {
        private string _email;
        private string _password;
        private DateTime _createdAt;

        public User() : base() { }
        // Constructor to initialize User, passing parameters to the base Player constructor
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

        [DataMember]
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        [DataMember]
        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }

        [DataMember]
        public DateTime CreatedAt
        {
            get { return _createdAt; }
            set { _createdAt = value; }
        }

        public override bool Equals(object obj)
        {
            return obj is User user && ID == user.ID;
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

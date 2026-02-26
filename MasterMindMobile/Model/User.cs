using System;
using System.Runtime.Serialization;

namespace Model
{
    [DataContract]
    public class User : Player
    {
        private string _email;
        private string _password;
        private string _salt;
        private DateTime _createdAt;

        public User() : base() { }
        // Constructor to initialize User, passing parameters to the base Player constructor
        public User(string name, string email, string password, string salt, int bulletElo, int blitzElo, int rapidElo, int id, DateTime createdAt) : base(bulletElo, blitzElo, rapidElo, name, id)
        {
            this._email = email;
            this._password = password;
            this._salt = salt;
            this._createdAt = createdAt;
        }
        public User(string name, string email, string password, string salt, int elo, int id, DateTime createdAt) : base(elo, name, id)
        {
            this._email = email;
            this._password = password;
            this._salt = salt;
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
        public string Salt
        {
            get { return _salt; }
            set { _salt = value; }
        }

        [DataMember]
        public DateTime CreatedAt
        {
            get { return _createdAt; }
            set { _createdAt = value; }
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

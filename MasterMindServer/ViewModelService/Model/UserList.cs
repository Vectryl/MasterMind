using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Model
{
    [DataContract]
    public class UserList
    {
        private List<User> _users;

        public UserList()
        {
            this._users = new List<User>();
        }

        public UserList(IEnumerable<User> users)
        {
            this._users = new List<User>(users);
        }

        [DataMember]
        public List<User> Users
        {
            get { return this._users; }
            set { this._users = value; }
        }

        public void Add(User user) { 
            this._users.Add(user);
        }

        // Other methods...
    }
}

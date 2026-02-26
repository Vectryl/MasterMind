using System.Collections.Generic;
using System.Linq;

namespace Model
{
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

        // this function will probably not be used due to the nature of the entities in this project.
        public UserList(IEnumerable<BaseEntity> entities)
        {
            // Initialize _users by selecting only those entities that are of type User
            this._users = entities.OfType<User>().ToList();
        }

        public List<User> Users
        {
            get { return this._users; }
            set { this._users = value; }
        }

        public void Add(User user)
        {
            this._users.Add(user);
        }
    }
}
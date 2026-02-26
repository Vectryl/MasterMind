using System.Runtime.Serialization;

namespace Model
{
    [DataContract]
    [KnownType(typeof(Player))]
    [KnownType(typeof(User))]
    public class BaseEntity
    {
        protected int _id;

        public BaseEntity() { }
        public BaseEntity(int id)
        {
            ID = id;
        }

        [DataMember]
        public int ID
        {
            get { return this._id; }
            set { this._id = value; }
        }
    }
}


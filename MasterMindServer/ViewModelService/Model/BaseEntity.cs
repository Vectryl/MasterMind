using System;
using System.Runtime.Serialization;

namespace Model
{
    [DataContract]  // Mark the class as serializable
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


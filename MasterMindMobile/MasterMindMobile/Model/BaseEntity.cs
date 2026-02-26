using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace Model
{
    [DataContract]
    public class BaseEntity
    {
        protected int _id;

        public BaseEntity() { }
        public BaseEntity(int id)
        {
            this._id = id;
        }

        [DataMember]
        public int ID
        {
            get
            {
                return this._id;
            }
            set
            {
                this._id = value;
            }
        }
    }
}

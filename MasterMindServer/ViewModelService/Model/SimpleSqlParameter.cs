using System.Data;
using System.Runtime.Serialization;

namespace Model
{
    [DataContract]
    public class SimpleSqlParameter
    {
        [DataMember]
        public string ParameterName { get; set; }

        [DataMember]
        public object Value { get; set; }

        [DataMember]
        public SqlDbType DbType { get; set; }

        [DataMember]
        public int Size { get; set; }
    }
}

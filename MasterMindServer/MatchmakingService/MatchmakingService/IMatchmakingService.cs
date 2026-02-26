using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using Model;

namespace MatchmakingService
{
    [ServiceContract(Namespace = "http://schemas.example.com/MatchmakingService")]
    public interface IMatchmakingService
    {
        [OperationContract]
        MatchmakingData GetMatchmakingData();

        [OperationContract]
        void RegisterTimeControl(int timeControl, string hashKey);

        [OperationContract]
        void AddPlayer(User player, string hashKey);

        [OperationContract]
        bool RemovePlayer(User player, string hashKey);

        [OperationContract]
        void Start(string hashKey);

        [OperationContract]
        void Stop(string hashKey);
    }

    [DataContract(Namespace = "http://schemas.example.com/Matchmaking")]
    public class MatchmakingData
    {
        public MatchmakingData()
        {
            ActiveTimeControls = new List<int>(); 
            ActiveTimeControlsCategories = new List<string>();
        }

        [DataMember]
        public bool IsActive { get; set; }

        [DataMember]
        public List<int> ActiveTimeControls { get; set; }

        [DataMember]
        public List<string> ActiveTimeControlsCategories { get; set; }
    }
}

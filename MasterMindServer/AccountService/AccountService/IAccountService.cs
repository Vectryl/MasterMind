using System;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using Model;

[ServiceContract]
public interface IAccountService
{
    bool ValidateHashKey(string hashKey);

    [OperationContract]
    Guid AddPlayer(AddUpdatePlayerRequest request);

    [OperationContract]
    [WebGet(UriTemplate = "/GetUser/{sessionToken}", ResponseFormat = WebMessageFormat.Json)]
    User GetUser(string sessionToken);

    [OperationContract]
    void UpdatePlayer(AddUpdatePlayerRequest request);

    [OperationContract]
    [WebInvoke(Method = "POST", UriTemplate = "/SetIsPlaying/{sessionToken}?isPlaying={isPlaying}", ResponseFormat = WebMessageFormat.Json)]
    void SetIsPlaying(bool isPlaying, string sessionToken);

    [OperationContract]
    [WebInvoke(Method = "POST", UriTemplate = "/SetIsInQueue/{sessionToken}?isInQueue={isInQueue}", ResponseFormat = WebMessageFormat.Json)]
    void SetIsInQueue(bool isInQueue, string sessionToken);

    void RemovePlayer(Guid sessionKey);

    [OperationContract]
    [WebInvoke(Method = "POST", UriTemplate = "/Logout?sessionToken={sessionToken}", ResponseFormat = WebMessageFormat.Json)]
    void Logout(string sessionToken);
}

[DataContract(Namespace = "MasterMind")]
public class AddUpdatePlayerRequest
{
    [DataMember]
    public User User { get; set; }
    [DataMember]
    public string HashKey { get; set; }
}
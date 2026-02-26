using Model;
using System;
using System.ServiceModel;

[ServiceContract]
public interface IGameService
{
    [OperationContract]
    GameLog Get(string sessionToken, string hashKey);

    [OperationContract]
    void Add(GameLog game, string hashKey);

    [OperationContract]
    string UpdatePlayer(string sessionToken, GameTurn turn, string hashKey);

    [OperationContract]
    void FinishGame(string sessionToken, string hashKey);

    [OperationContract]
    void End(string sessionToken, string hashKey);

    [OperationContract]
    void Forfeit(string sessionToken, string hashKey);
}

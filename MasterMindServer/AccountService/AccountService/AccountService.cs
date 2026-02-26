using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text.Json;
using Model;

[ServiceBehavior(InstanceContextMode = InstanceContextMode.Single, IncludeExceptionDetailInFaults = true)]
public class AccountService : IAccountService
{
    private readonly string _validHashKey;
    private readonly ConcurrentDictionary<Guid, User> _liveUsers;

    public AccountService()
    {

    }
    public AccountService(string validHashKey, ConcurrentDictionary<Guid, User> liveUsers)
    {
        _validHashKey = validHashKey;
        _liveUsers = liveUsers;
    }

    public bool ValidateHashKey(string hashKey)
    {
        if (hashKey != _validHashKey)
        {
            Console.WriteLine("Access with incorrect key denied\n");
            return false;
        }
        return true;
    }

    public Guid AddPlayer(AddUpdatePlayerRequest request)
    {
        if (!ValidateHashKey(request.HashKey))
            return Guid.Empty;

        if (_liveUsers.Values.Any(u => u.ID == request.User.ID))
            return _liveUsers.Keys.FirstOrDefault(key => _liveUsers[key].ID == request.User.ID);

        request.User.LastContact = DateTime.Now;
        Guid sessionToken = Guid.NewGuid();
        if (_liveUsers.TryAdd(sessionToken, request.User))
        {
            request.User.SessionToken = sessionToken.ToString();
        }

        return sessionToken;
    }

    public void UpdatePlayer(AddUpdatePlayerRequest request)
    {
        if (!ValidateHashKey(request.HashKey))
            return;
        try
        {
            if (Guid.TryParse(request.User.SessionToken, out Guid token))
                _liveUsers[token] = request.User;
        }
        catch
        {

        }
    }

    [WebInvoke(Method = "POST", UriTemplate = "/SetIsPlaying/{sessionToken}?isPlaying={isPlaying}", ResponseFormat = WebMessageFormat.Json)]
    public void SetIsPlaying(bool isPlaying, string sessionToken)
    {
        User user = null;
        if (Guid.TryParse(sessionToken, out Guid token))
            _liveUsers.TryGetValue(token, out user);

        if (user == null)
            return;

        user.IsPlaying = isPlaying;
        user.IsInQueue = isPlaying ? false : user.IsInQueue;
    }

    [WebInvoke(Method = "POST", UriTemplate = "/SetIsInQueue/{sessionToken}?isInQueue={isInQueue}", ResponseFormat = WebMessageFormat.Json)]
    public void SetIsInQueue(bool isInQueue, string sessionToken)
    {
        User user = null;
        if (Guid.TryParse(sessionToken, out Guid token))
            _liveUsers.TryGetValue(token, out user);

        if (user == null)
            return;
        user.IsInQueue = isInQueue;
        user.IsPlaying = isInQueue ? false : user.IsPlaying;
    }


    [WebGet(UriTemplate = "/GetUser/{sessionToken}", ResponseFormat = WebMessageFormat.Json)]
    public User GetUser(string sessionToken)
    {
        try
        {
            if (!Guid.TryParse(sessionToken, out Guid token))
            {
                throw new WebFaultException<string>(
                    JsonSerializer.Serialize(new { Error = "Invalid session token" }),
                    HttpStatusCode.BadRequest
                );
            }

            if (!_liveUsers.TryGetValue(token, out User user))
            {
                return null; 
            }

            user.LastContact = DateTime.Now;
            user.StartedWaiting = user.StartedWaiting == new DateTime() ? DateTime.Now : user.StartedWaiting;

            return user;
        }
        catch (Exception ex)
        {   
            if (ex is WebFaultException)
                throw ex;
            throw new WebFaultException<string>(
                JsonSerializer.Serialize(new
                {
                    Error = "Server error",
                    Details = ex.Message
                }),
                HttpStatusCode.InternalServerError
            );
        }
    }

    public void RemovePlayer(Guid sessionToken)
    {
        _liveUsers.TryRemove(sessionToken, out _);
    }

    [WebInvoke(Method = "POST", UriTemplate = "/Logout?sessionToken={sessionToken}", ResponseFormat = WebMessageFormat.Json)]
    public void Logout(string sessionToken)
    {
        if (Guid.TryParse(sessionToken, out Guid parsedSessionToken) && _liveUsers.ContainsKey(parsedSessionToken))
        {
            _liveUsers.TryRemove(parsedSessionToken, out _);
        }
    }
}

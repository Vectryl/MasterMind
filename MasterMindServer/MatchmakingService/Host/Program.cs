using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using MatchmakingService;
using System;
using System.Collections.Generic;
using System.Diagnostics;

internal class Program
{
    static void Main(string[] args)
    {
        string serviceBaseAddress = args.Length > 0 ? args[0] : "http://192.168.7.20:8080/MatchmakingService";

        string hashKey = args.Length > 1 ? args[1] : string.Empty;

        string gameServiceAdress = args.Length > 2 ? args[2] : "http://192.168.7.20:8080/GameService";

        // if there is a gameServiceAdress there also must be a gameServiceKey. Program potential crash here is a feature.
        string gameServiceHashKey = args.Length > 2 ? args[3] : Guid.NewGuid().ToString();

        string accountServiceAdress = args.Length > 4 ? args[4] : "http://192.168.7.20:8080/AccountService";

        string accountServiceHashKey = args.Length > 4 ? args[5] : Guid.NewGuid().ToString();

        if (args.Length <= 4)
            throw new Exception("This code cannot be ran without proper argumnts");

        CreateHostBuilder(hashKey, serviceBaseAddress, new GameServiceClient(gameServiceAdress, gameServiceHashKey),
            new AccountServiceClient(accountServiceAdress, accountServiceHashKey)).Build().Run();
    }
    public static IHostBuilder CreateHostBuilder(string hashKey, string serviceBaseAddress, 
        GameServiceClient gameServiceClient, AccountServiceClient accountServiceClient) =>
        Host.CreateDefaultBuilder()
        .ConfigureServices((hostContext, services) =>
        {
            // Registering each WCF service host as a hosted service
            services.AddHostedService(serviceProvider =>
            {
                var userServiceHost = new WcfServiceHost<Service>(hashKey, serviceBaseAddress, gameServiceClient, accountServiceClient);
                return userServiceHost;
            });
        });
}


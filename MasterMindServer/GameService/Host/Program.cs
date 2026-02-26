using System;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using GameService;
using System.Collections.Generic;
using System.Diagnostics;

internal class Program
{
    static void Main(string[] args)
    {
        string serviceBaseAddress = args.Length > 0 ? args[0] : "http://192.168.7.20:8080/GameService";

        string hashKey = args.Length > 1 ? args[1] : string.Empty;

        string viewModelServiceAdress = args.Length > 2 ? args[2] : "http://192.168.7.20:8080/ViewModelService";

        // if there is a viewModelServiceAdress there also must be a viewModelServiceKey. Program potential crash here is a feature.
        string viewModelServiceHashKey = args.Length > 2 ? args[3] : Guid.NewGuid().ToString();

        string accountServiceAdress = args.Length > 4 ? args[4] : "http://192.168.7.20:8080/AccountService";

        string accountServiceHashKey = args.Length > 4 ? args[5] : Guid.NewGuid().ToString();

        if (args.Length <= 4)
            throw new Exception("This code cannot be ran without proper argumnts");

        CreateHostBuilder(hashKey, serviceBaseAddress, new ViewModelServiceClient(viewModelServiceAdress, viewModelServiceHashKey), 
            new AccountServiceClient(accountServiceAdress, accountServiceHashKey)).Build().Run();
    }
    public static IHostBuilder CreateHostBuilder(string hashKey, string serviceBaseAddress, 
        ViewModelServiceClient viewModelServiceClient, AccountServiceClient accountServiceClient) 
        => Host.CreateDefaultBuilder()
       .ConfigureServices((hostContext, services) =>
       {
           services.AddHostedService(serviceProvider =>
           {
               var userServiceHost = new WcfServiceHost<Service>(hashKey, serviceBaseAddress, viewModelServiceClient, accountServiceClient);
               return userServiceHost;
           });
       });
}

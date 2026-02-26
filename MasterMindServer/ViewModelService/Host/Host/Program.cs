using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ViewModelService;
using ViewModel;
using System.Data.SqlClient;
using System.ServiceModel.Description;

public class Program
{
    public static void Main(string[] args)
    {
        string serviceBaseAddress = args.Length > 0 ? args[0] : "http://192.168.7.20:8080/ViewModelService";

        string hashKey = args.Length > 1 ? args[1] : string.Empty;

        string connectionString = args.Length > 2 ? args[2] : null;

        ConnectionString.InitializeConnectionString(connectionString);

        CreateHostBuilder(hashKey, serviceBaseAddress).Build().Run();

        Console.WriteLine("Pres Any Key to Close.");
        Console.ReadKey();
    }

    public static IHostBuilder CreateHostBuilder(string hashKey, string serviceBaseAddress) =>
        Host.CreateDefaultBuilder()
            .ConfigureServices((hostContext, services) =>
            {
                // Registering each WCF service host as a hosted service
                services.AddHostedService(serviceProvider =>
                {
                    var userServiceHost = new WcfServiceHost<Service>(hashKey, serviceBaseAddress);
                    return userServiceHost;
                });
            });
}

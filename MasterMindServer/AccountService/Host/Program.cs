using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Concurrent;
using System.ServiceModel.Configuration;
using Model;
using System.IO;
using System.Runtime.ConstrainedExecution;
using System.Xml.Linq;
public class Program
{
    public static void Main(string[] args)
    {
        string hashKey = string.Empty;  
        string serviceBaseAddress = "http://192.168.7.20:8080/AccountService";  

        if (args.Length > 0)
            serviceBaseAddress = args[0];  

        if (args.Length > 1)
            hashKey = args[1];  
        
        if (args.Length != 0)
            hashKey = args[1];  

        CreateHostBuilder(args, hashKey, serviceBaseAddress).Build().Run();
    }

    public static IHostBuilder CreateHostBuilder(string[] args, string hashKey, string serviceBaseAddress) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureServices((hostContext, services) =>
            {
                services.AddHostedService(serviceProvider =>
                {
                    var wcfServiceHost = new WcfServiceHost(hashKey, new ConcurrentDictionary<Guid, User>(), serviceBaseAddress);
                    return wcfServiceHost;
                });
            });
}


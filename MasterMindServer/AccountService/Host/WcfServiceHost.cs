using Microsoft.Extensions.Hosting;
using System;
using System.ServiceModel;
using System.Threading.Tasks;
using System.Threading;
using System.ServiceModel.Web;
using System.Collections.Concurrent;
using System.ServiceModel.Description;
using Model;

public class WcfServiceHost : UserCleanup, IHostedService
{
    private readonly string _hashKey;
    private readonly string _serviceBaseAddress;
    private ServiceHost _serviceHost;

    public WcfServiceHost(string hashKey, ConcurrentDictionary<Guid, User> liveUsers, string serviceBaseAddress) : base(liveUsers)
    {
        _hashKey = hashKey;
        _serviceBaseAddress = serviceBaseAddress; 
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine($"Starting WCF Service with hash key: {_hashKey}");

        var accountService = new AccountService(_hashKey, _liveUsers);
        _serviceHost = new ServiceHost(accountService, new Uri(_serviceBaseAddress));

        var wsBinding = new WSHttpBinding(SecurityMode.Message);
        wsBinding.Security.Message.ClientCredentialType = MessageCredentialType.Windows;
        _serviceHost.AddServiceEndpoint(
            typeof(IAccountService),
            wsBinding,
            "soap"
        );

        var restBinding = new WebHttpBinding();
        var restEndpoint = _serviceHost.AddServiceEndpoint(
            typeof(IAccountService),
            restBinding,
            "rest"
        );
        restEndpoint.Behaviors.Add(new WebHttpBehavior());

        ConfigureCommonBehaviors();

        Console.WriteLine($"SOAP endpoint: {_serviceBaseAddress}/soap");
        Console.WriteLine($"REST endpoint: {_serviceBaseAddress}/rest");

        _serviceHost.Open();

        return Task.CompletedTask;
    }

    private void ConfigureCommonBehaviors()
    {
        var debugBehavior = _serviceHost.Description.Behaviors.Find<ServiceDebugBehavior>()
                            ?? new ServiceDebugBehavior();
        debugBehavior.IncludeExceptionDetailInFaults = true;
        debugBehavior.HttpHelpPageEnabled = true;

        if (_serviceHost.Description.Behaviors.Find<ServiceDebugBehavior>() == null)
        {
            _serviceHost.Description.Behaviors.Add(debugBehavior);
        }

        var metadataBehavior = _serviceHost.Description.Behaviors.Find<ServiceMetadataBehavior>()
                               ?? new ServiceMetadataBehavior();
        metadataBehavior.HttpGetEnabled = true;

        if (_serviceHost.Description.Behaviors.Find<ServiceMetadataBehavior>() == null)
        {
            _serviceHost.Description.Behaviors.Add(metadataBehavior);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("Stopping WCF Service...");

        _serviceHost?.Close();

        Console.WriteLine("Stopped WCF Service.");

        return Task.CompletedTask;
    }
}
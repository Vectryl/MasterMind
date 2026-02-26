using Microsoft.Extensions.Hosting;
using System;
using System.ServiceModel;
using System.Threading;
using System.Threading.Tasks;
using GameService;
public class WcfServiceHost<TService> : IHostedService
{
    private readonly string _hashKey;
    private readonly string _serviceBaseAddress;
    private ServiceHost _serviceHost;
    private readonly ViewModelServiceClient _viewModelServiceClient;
    private readonly AccountServiceClient _accountServiceClient;

    public WcfServiceHost(string hashKey, string serviceBaseAddress, ViewModelServiceClient viewServiceClient, AccountServiceClient accountServiceClient)
    {
        _hashKey = hashKey;
        _serviceBaseAddress = serviceBaseAddress;
        _viewModelServiceClient = viewServiceClient;
        _accountServiceClient = accountServiceClient;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine($"Starting WCF Service for {typeof(TService).Name} with hash key: {_hashKey}");

        var serviceInstance = new Service(_hashKey, _viewModelServiceClient, _accountServiceClient);
        _serviceHost = new ServiceHost(serviceInstance, new Uri(_serviceBaseAddress));

        var binding = new WSHttpBinding(SecurityMode.Message);
        binding.Security.Message.ClientCredentialType = MessageCredentialType.Windows;

        _serviceHost.AddServiceEndpoint(typeof(IGameService), binding, "");

        _serviceHost.Open();

        Console.WriteLine($"Service started for {typeof(TService).Name} at: {_serviceBaseAddress}");
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine($"Stopping WCF Service for {typeof(TService).Name}...");
        _serviceHost?.Close();
        Console.WriteLine($"Stopped WCF Service for {typeof(TService).Name}.");
        return Task.CompletedTask;
    }
}
using Microsoft.Extensions.Hosting;
using System;
using System.ServiceModel;
using System.Threading;
using System.Threading.Tasks;
using ViewModelService;

public class WcfServiceHost<TService> : IHostedService
{
    private readonly string _hashKey;
    private readonly string _serviceBaseAddress;
    private ServiceHost _serviceHost;

    public WcfServiceHost(string hashKey, string serviceBaseAddress)
    {
        _hashKey = hashKey;
        _serviceBaseAddress = serviceBaseAddress;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine($"Starting WCF Service for {typeof(TService).Name} with hash key: {_hashKey}");

        // Create an instance of the service (generic to support all 3 services)
        var serviceInstance = new Service(_hashKey);
        _serviceHost = new ServiceHost(serviceInstance, new Uri(_serviceBaseAddress));

        var serviceContractType = GetServiceContractType(typeof(TService));

        var binding = new WSHttpBinding(SecurityMode.Message);
        binding.Security.Message.ClientCredentialType = MessageCredentialType.Windows;

        _serviceHost.AddServiceEndpoint(typeof(IViewModelService), binding, "");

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

    // Helper method to get the service contract type dynamically
    private static Type GetServiceContractType(Type serviceType)
    {
        // Check if the service type implements a service contract interface
        foreach (var iface in serviceType.GetInterfaces())
        {
            if (iface.GetCustomAttributes(typeof(ServiceContractAttribute), false).Length > 0)
            {
                return iface;
            }
        }
        throw new InvalidOperationException($"No ServiceContract found for service type {serviceType.FullName}");
    }

}

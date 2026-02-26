using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Model;
public class UserCleanup : BackgroundService
{
    private static readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(1); // Interval to run the check
    private static readonly TimeSpan UserTimeout = TimeSpan.FromMinutes(10); // User timeout duration
    protected readonly ConcurrentDictionary<Guid, User> _liveUsers;

    public UserCleanup(ConcurrentDictionary<Guid, User> liveUsers)
    {
        _liveUsers = liveUsers;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;

                // Iterate through the live users
                foreach (var kvp in _liveUsers.ToList())  // .ToList() to avoid modification during iteration
                {
                    if ((now - kvp.Value.LastContact) > UserTimeout)  // Check if user timeout has been exceeded
                    {
                        _liveUsers.TryRemove(kvp.Key, out _);  // Remove user from the dictionary
                    }
                }

                await Task.Delay(CheckInterval, stoppingToken);  // Wait before running again
            }
        }
        catch (TaskCanceledException)
        {
            // Handle graceful shutdown if cancellation is requested
        }
        catch (Exception ex)
        {
            // Log other unexpected exceptions
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xamarin.Forms;
using MasterMindMobile.Pages;
using MasterMindMobile.ApiClients;
using MasterMindMobile.ServiceClients;
using MasterMindMobile.Helpers;
using Xamarin.Essentials;
using System.Text.RegularExpressions;
using MasterMindWebBrowserService.ApiClients;

namespace MasterMindMobile
{
    public partial class App : Application
    {
        private CancellationTokenSource _cancellationTokenSource;
        private SemaphoreSlim _discoveryLock = new SemaphoreSlim(1, 1);
        private bool _isChecking;

        public App()
        {
            InitializeComponent();
            new MobileAppApiClient("http://127.0.0.1");
            MainPage = new LoadingPage();
            _ = StartServerDiscovery(); // Fire and forget async task
        }

        private async Task StartServerDiscovery()
        {
            if (!await _discoveryLock.WaitAsync(0))
                return;

            try
            {
                _isChecking = true;
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = new CancellationTokenSource();

                // Check if we're actually connected to WiFi
                /*if (Connectivity.NetworkAccess != NetworkAccess.Internet ||
                    !Connectivity.ConnectionProfiles.Contains(ConnectionProfile.WiFi))
                {
                    ShowErrorPage("Please connect to the hotspot first");
                    return;
                }*/

                // Common hotspot IP patterns (Android + iOS)
                var commonBases = new List<string>
                {
                    //"http://192.168.42.",  // Most common Android hotspot
                    //"http://192.168.43.",  // Alternate Android
                    "http://192.168.154.", // Alternate Android, showed up first time using hotspot
                    "http://192.168.62.", // Alternate Android, showed upfirst time at class
                    //"http://192.168.1.",   // Common router default
                    "http://192.168.7."   // Another router default, At my house
                    //"http://10.0.0.",      // Some corporate networks
                    //"http://172.20.10."    // Common iOS hotspot
                };

                var commonEnds = new List<string>();
                for (int i = 1; i < 300; i++)
                    commonEnds.Add(i.ToString());

                var tasks = new List<Task<string>>();
                string foundAddress = null;
                var portsToCheck = new[] { 8081 }; 

                try
                {
                    // Scan all common bases and ports
                    foreach (var baseAddress in commonBases)
                    {
                        foreach (string end in commonEnds)
                        {
                            if (_cancellationTokenSource.IsCancellationRequested)
                                break;

                            foreach (var port in portsToCheck)
                            {
                                string ip = $"{baseAddress}{end}:{port}";
                                tasks.Add(CheckServerAsync(ip, _cancellationTokenSource.Token));

                                // Limit concurrent requests to 100
                                if (tasks.Count >= 100)
                                {
                                    await Task.WhenAny(tasks);
                                    tasks.RemoveAll(t => t.IsCompleted && string.IsNullOrEmpty(t.Result));
                                }
                            }
                        }
                    }

                    // Wait for any successful response
                    while (tasks.Count > 0 && !_cancellationTokenSource.IsCancellationRequested)
                    {
                        var completedTask = await Task.WhenAny(tasks);
                        tasks.Remove(completedTask);

                        string result = await completedTask;
                        if (!string.IsNullOrEmpty(result))
                        {
                            foundAddress = result;
                            _cancellationTokenSource.Cancel();
                            break;
                        }
                    }
                }
                catch (TaskCanceledException) { /* Expected when cancelled */ }

                Device.BeginInvokeOnMainThread(() =>
                {
                    if (!string.IsNullOrEmpty(foundAddress))
                    {
                        GlobalValues.ServerAddress = foundAddress;
                        MobileAppApiClient.Instance.ChangeBaseAddress(foundAddress);
                        new AccountApiClient($"{foundAddress}/api");
                        new AccountServiceClient($"{foundAddress}/AccountService");
                        new ViewModelApiClient($"{foundAddress}/api");
                        new GameApiClient($"{foundAddress}/api");
                        new MatchmakingApiClient($"{foundAddress}/api");
                        MainPage = new ContainerPage();
                    }
                    else
                    {
                        ShowErrorPage("Server not found.");
                    }
                });
            }
            finally
            {
                _isChecking = false;
                _discoveryLock.Release();
            }
        }

        private async Task<string> CheckServerAsync(string ip, CancellationToken ct)
        {
            try
            {
                bool isValid = await MobileAppApiClient.Instance.IsServerAdress(ip, ct);
                return isValid ? ip : null;
            }
            catch (OperationCanceledException)
            {
                return null;
            }
        }

        private string GetLocalIPv4()
        {
            try
            {
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        string ipString = ip.ToString();
                        if (IsPrivateIP(ipString))
                        {
                            return ipString;
                        }
                    }
                }
            }
            catch { }
            return null;
        }
        private bool IsPrivateIP(string ipAddress)
        {
            var parts = ipAddress.Split('.');
            if (parts.Length != 4) return false;

            // Check for private IP ranges:
            // 10.x.x.x
            // 172.16.x.x-172.31.x.x
            // 192.168.x.x
            int first = int.Parse(parts[0]);
            int second = int.Parse(parts[1]);

            switch (first)
            {
                case 10:
                    return true;
                case 172:
                    return second >= 16 && second <= 31;
                case 192:
                    return second == 168;
                default:
                    return false;
            };
        }

        private void ShowErrorPage(string exMessage)
        {
            var errorPage = new ErrorPage("Server connection failed! " + exMessage, true);
            var retryButton = errorPage.FindByName<Button>("RetryButton");
            retryButton.Clicked += OnRetryClicked;
            MainPage = errorPage;
        }

        private async void OnRetryClicked(object sender, EventArgs e)
        {
            if (_isChecking) return;

            // Remove previous handler to avoid multiple subscriptions
            if (sender is Button button)
                button.Clicked -= OnRetryClicked;

            Device.BeginInvokeOnMainThread(() => MainPage = new LoadingPage());
            await StartServerDiscovery();
        }
    }
}
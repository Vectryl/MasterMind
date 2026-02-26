using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using API;
using System.Net.Sockets;
using System.Net;
using API.ServiceClients;

namespace MasterMind
{
    internal class Program
    {
        [DllImport("kernel32.dll", ExactSpelling = true)]
        private static extern IntPtr GetConsoleWindow();

        // Import the SetWindowPos function from user32.dll
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        static int currentConsoles = 0;

        static readonly string ip = GetLocalIPv4();

        #region Paths

        private static readonly string basePath = Path.GetFullPath(Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            @"..\..\..\.." // Adjust based on your project depth
        ));

        static readonly string accountServicePath = Path.Combine(
        basePath,
        @"AccountService\Host\bin\Debug\Host.exe"
    );
        static readonly string viewModelServicePath = Path.Combine(
            basePath,
            @"ViewModelService\Host\Host\bin\Debug\Host.exe"
        );
        static readonly string gameServicePath = Path.Combine(
            basePath,
            @"GameService\Host\bin\Debug\Host.exe"
        );
        static readonly string matchmakingServicePath = Path.Combine(
            basePath,
            @"MatchmakingService\Host\bin\Debug\Host.exe"
        );
        static readonly string webBrowserServicePath = Path.Combine(
            basePath,
            @"MasterMindWebBrowserService\MasterMindWebBrowserService\bin\debug\net8.0\MasterMindWebBrowserService.exe"
        );

        #endregion

        static List<Process> proccesses = new List<Process>();

        static void Main(string[] args)
        {
            Console.CancelKeyPress += new ConsoleCancelEventHandler(OnCancelKeyPress);

            IntPtr handle = GetConsoleWindow();
            SetConsolSize(handle);

            try
            {
                StartAccountService();

                StartViewModelService();

                StartGameService();

                StartMatchmakingService();

                StartWebBrowserService();

                StartWebApi(); // keeps the app running
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Cleanup();
            }
        }

        static void Cleanup()
        {
            Console.WriteLine("Performing cleanup...");

            AccountServiceClient.Instance?.Close();
            ViewModelServiceClient.Instance?.Close();
            GameServiceClient.Instance?.Close();
            MatchmakingServiceClient.Instance?.Close();

            foreach (Process process in proccesses)
            {
                try
                {
                    process.Kill();
                }
                catch { }
            }

            Console.WriteLine("Cleanup completed.");
        }

        #region StartServices

        public static void StartService(string servicePath, Dictionary<string, string> arguments)
        {
            try
            {
                string argumentsString = GetArgumentsString(arguments);
                // Pass the dynamically built arguments string to Host.exe
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = servicePath,
                    Arguments = argumentsString,  // Pass the dynamically built arguments string
                    WorkingDirectory = Path.GetDirectoryName(servicePath), // remove if troublesome
                    UseShellExecute = true,   // To run the executable in a separate window
                    CreateNoWindow = false   // Show the window (set to true if you don't want to show the window)
                };

                // Start the process to execute Host.exe
                Process process = Process.Start(startInfo);
                proccesses.Add(process);

                // Give some time for the console window to be created
                System.Threading.Thread.Sleep(100); // Adjust if needed

                SetConsolSize(process);

                Console.Write($"Service started with parameters: ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(argumentsString);
                Console.ForegroundColor = ConsoleColor.White;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting service: {ex.Message}");
            }
        }

        public static void StartAccountService()
        {
            // The hash key should be obtained securely or passed to the client
            string hashKey = Guid.NewGuid().ToString();  // Example hash key
            string address = "http://" + ip + ":8081/AccountService";

            Dictionary<string, string> arguments = new Dictionary<string, string>();
            arguments["address"] = address;
            arguments["hashKey"] = hashKey;

            // Start the service (Host.exe) before interacting with the WCF service
            StartService(accountServicePath, arguments);

            new AccountServiceClient($"{address}/soap", address, hashKey);
        }
        public static void StartViewModelService()
        {
            // The hash key should be obtained securely or passed to the client
            string hashKey = Guid.NewGuid().ToString();  // Example hash key
            string address = "http://" + ip + ":8081/ViewModelService";

            Dictionary<string, string> arguments = new Dictionary<string, string>();
            arguments["address"] = address;
            arguments["hashKey"] = hashKey;
            arguments["connectionString"] = null;

            StartService(viewModelServicePath, arguments);

            new ViewModelServiceClient(address, hashKey);
        }
        public static void StartGameService()
        {
            // The hash key should be obtained securely or passed to the client
            string hashKey = Guid.NewGuid().ToString();  // Example hash key
            string address = "http://" + ip + ":8081/GameService";

            Dictionary<string, string> arguments = new Dictionary<string, string>();
            arguments["address"] = address;
            arguments["hashKey"] = hashKey;
            arguments["viewModelServiceAdress"] = ViewModelServiceClient.Instance._serviceUrl;
            arguments["viewModelServiceHashKey"] = ViewModelServiceClient.Instance._serviceHashKey;
            arguments["accountServiceAdress"] = AccountServiceClient.Instance._serviceUrl;
            arguments["accountServiceHashKey"] = AccountServiceClient.Instance._serviceHashKey;

            StartService(gameServicePath, arguments);

            new GameServiceClient(address, hashKey);
        }
        public static void StartMatchmakingService()
        {
            // The hash key should be obtained securely or passed to the client
            string hashKey = Guid.NewGuid().ToString();  // Example hash key
            string address = "http://" + ip + ":8081/MatchmakingService";

            Dictionary<string, string> arguments = new Dictionary<string, string>();
            arguments["address"] = address;
            arguments["hashKey"] = hashKey;
            arguments["gameServiceAdress"] = GameServiceClient.Instance._serviceUrl;
            arguments["gameServiceHashKey"] = GameServiceClient.Instance._serviceHashKey;
            arguments["accountServiceAdress"] = AccountServiceClient.Instance._serviceUrl;
            arguments["accountServiceHashKey"] = AccountServiceClient.Instance._serviceHashKey;

            StartService(matchmakingServicePath, arguments);

            new MatchmakingServiceClient(address, hashKey);
        }

        public static void StartWebBrowserService()
        {
            string serIp = ip;

            Dictionary<string, string> arguments = new Dictionary<string, string>();
            arguments["ip"] = serIp;
            arguments["mainServerAdress"] = "http://" + ip + ":8081/api";
            arguments["accountServiceAdress"] = AccountServiceClient.Instance.ServerAddress;

            StartService(webBrowserServicePath, arguments);
        }

        public static void StartWebApi()
        {
            string[] apiArgs = { "http://" + ip + ":8081/api" };
            API.Program.Main(apiArgs);
        }

        public static string GetArgumentsString(Dictionary<string, string> arguments)
        {
            string argumentsString = string.Empty;

            foreach (var arg in arguments)
            {
                argumentsString += $" {arg.Value}"; 
            }

            argumentsString = argumentsString.Trim();

            return argumentsString;
        }

        #endregion

        #region Utils
        static void OnCancelKeyPress(object sender, ConsoleCancelEventArgs e)
        {
            Console.WriteLine("Ctrl+C detected. Preparing to exit...");
            e.Cancel = false;  // Set to true if you want to prevent immediate exit
            Cleanup();
        }
        static void SetConsolSize(Process process)
        {
            SetConsolSize(process.MainWindowHandle);
        }
        static void SetConsolSize(IntPtr handle)
        {
            if (handle == IntPtr.Zero)
                return;
            // Get screen dimensions
            int screenWidth = (int)((double)Console.LargestWindowWidth * 8); // Approximate pixel width
            int screenHeight = (int)((double)Console.LargestWindowHeight * 16.5); // Approximate pixel height

            // Calculate grid dimensions
            int rows = 2; // 2 rows
            int cols = 3; // 3 columns
            int windowWidth = screenWidth / cols;
            int windowHeight = screenHeight / rows;

            // Calculate position based on console index
            int x = (currentConsoles % cols) * windowWidth - 6;
            int y = (currentConsoles / cols) * windowHeight;

            SetWindowPos(handle, IntPtr.Zero, x, y, windowWidth, windowHeight, 0);

            currentConsoles++;
        }

        public static string GetLocalIPv4()
        {
            string localIP = string.Empty;
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    localIP = ip.ToString();
                    break;
                }
            }

            if (string.IsNullOrEmpty(localIP))
            {
                throw new Exception("No IPv4 address found!");
            }

            return localIP;
        }

        #endregion
    }
}

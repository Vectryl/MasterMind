using MasterMindWebBrowserService;
using MasterMindWebBrowserService.ApiClients;

class Program
{
    public static string ip;
    public static void Main(string[] args)
    {
        ip = args.Length > 0 ? args[0] : "192.168.7.24";
        string mainServerAddress = args.Length > 1 ? args[1] : $"http://{ip}:8081/api";
        string AccountServiceAddress = args.Length > 2 ? args[2] : $"http://{ip}:8081/AccountService";

        Console.WriteLine($"Main server adress: {mainServerAddress}");

        // Initialize API clients
        new AccountApiClient(mainServerAddress);
        new ViewModelApiClient(mainServerAddress);
        new GameApiClient(mainServerAddress);
        new MatchmakingApiClient(mainServerAddress);
        new AccountServiceClient(AccountServiceAddress);

        // Setup WebApplicationBuilder
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container
        builder.Services.AddRazorPages();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddControllers();

        builder.Services.AddSingleton<WebSocketService>();
        builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

        builder.WebHost.UseUrls($"https://{ip}:7078", $"http://{ip}:5010");

        // Environment configuration
        builder.Configuration.AddEnvironmentVariables();
        builder.Environment.EnvironmentName = "Development";

        var app = builder.Build();

        // Call to configure middleware
        Configure(app);

        Console.WriteLine("Wait for matchmaking service to start then press any key");
        Console.ReadLine();

        MatchmakingApiClient.Instance.GetMatchmakingData().Wait();
        RefreshMatchMakingData();

        // Start the application
        app.Run();   
    }

    static void Configure(WebApplication app)
    {
        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=General}/{action}"
            );

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthorization();

        app.UseMiddleware<ThemeMiddleware>();
        app.UseMiddleware<LoggingMiddleware>();

        app.MapRazorPages();

        app.UseWebSockets();

        app.Map("/game-queue", async context =>
        {
            if (context.WebSockets.IsWebSocketRequest)
            {
                var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                var webSocketService = app.Services.GetRequiredService<WebSocketService>();
                await webSocketService.HandleWebSocketQueueAsync(webSocket);
            }
            else
            {
                context.Response.StatusCode = 400;
            }
        });
        app.Map("/game-ongoing", async context =>
        {
            if (context.WebSockets.IsWebSocketRequest)
            {
                var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                var webSocketService = app.Services.GetRequiredService<WebSocketService>();
                await webSocketService.HandleWebSocketOngoingAsync(webSocket);
            }
            else
            {
                context.Response.StatusCode = 400;
            }
        });
    }

    static async void RefreshMatchMakingData()
    {
        while (true) {
            await Task.Delay(10000);
            MatchmakingApiClient.Instance.GetMatchmakingData();
        }
    }
}

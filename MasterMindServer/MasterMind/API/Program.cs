using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Routing;
using System.Web.Http.SelfHost;
using System.Web.Routing;

namespace API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Define the base address for the Web API
            string baseAddress = args.Length > 0 ? args[0] : "http://192.168.7.20:8081/api";

            HttpSelfHostConfiguration config = new HttpSelfHostConfiguration(new Uri(baseAddress));

            config.MapHttpAttributeRoutes();

            // Enable routing
            config.Routes.MapHttpRoute(
                name: "API Default",
                routeTemplate: "{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
            config.Routes.MapHttpRoute(
                name: "API23 44Default",
                routeTemplate: "{controller}/{function}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            config.IncludeErrorDetailPolicy = IncludeErrorDetailPolicy.Always;
            config.MessageHandlers.Add(new RouteDebugger());

            HttpSelfHostServer server = new HttpSelfHostServer(config);

            try
            {
                server.OpenAsync().Wait();
                Console.WriteLine("Web API is running at " + baseAddress);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while starting the server: " + ex.Message);
                return;  // Exit the program if the server fails to start
            }

            Console.WriteLine("Press Ctrl+c or Enter to exit.");
            Console.ReadLine();

            try
            {
                server.CloseAsync().Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while closing the server: " + ex.Message);
            }
        }
    }
    public class RouteDebugger : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Console.WriteLine($"Request: {request.Method} {request.RequestUri}");
            var response = await base.SendAsync(request, cancellationToken);
            Console.WriteLine($"Response: {response.StatusCode}");
            return response;
        }
    }
}

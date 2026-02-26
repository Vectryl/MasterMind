using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MasterMindDesktopControl
{
    class StaticElements
    {
        public static Lazy<HttpClient> httpClient = new Lazy<HttpClient>(() =>
            new HttpClient { Timeout = TimeSpan.FromSeconds(15) });
        public static string sessionToken;

        public static void InitializeHttpClient(string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new ArgumentException("Invalid base URL");

            httpClient.Value.BaseAddress = new Uri(baseUrl);
        }
    }
}

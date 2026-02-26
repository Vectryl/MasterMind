using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MasterMindDesktopControl.ApiClients
{
    class MatchmakingApiClient
    {
        private static Lazy<HttpClient> _httpClient = StaticElements.httpClient;
        private static string _controllerRoute = "/api/matchmaking";

        public static async Task<MatchmakingData> GetMatchmakingData()
        {
            try
            {
                var response = await _httpClient.Value.GetAsync($"{_httpClient.Value.BaseAddress}{_controllerRoute}/GetMatchmakingData");

                response.EnsureSuccessStatusCode();
                string responseString = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<MatchmakingData>(responseString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error GettingMatchmaking Data: {ex.Message}");
                return new MatchmakingData() { IsActive = false };
            }
        }
    }
}

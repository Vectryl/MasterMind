using Model;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Threading;


namespace MasterMindWebBrowserService.ApiClients
{
    public class MatchmakingApiClient
    {
        public static MatchmakingApiClient Instance { get; private set; }

        private readonly HttpClient _httpClient;

        public MatchmakingApiClient(string baseUrl)
        {
            _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            Instance = this;
        }

        public async Task<MatchmakingData> GetMatchmakingData()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/matchmaking/GetMatchmakingData");

                response.EnsureSuccessStatusCode();
                string responseString = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<MatchmakingData>(responseString);
            }
            catch (Exception ex)
            {
                return new MatchmakingData() { IsActive = false };
            }
        }

        public async Task<bool> AddPlayerAsync(User player)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(player);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_httpClient.BaseAddress}/matchmaking/AddPlayer", content);

                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding player: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> RemovePlayerAsync(User player)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(player);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_httpClient.BaseAddress}/matchmaking/RemovePlayer", content);

                response.EnsureSuccessStatusCode();
                var responseString = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<bool>(responseString); // or bool.Parse(responseString)
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error removing player: {ex.Message}");
                return false;
            }
        }
    }

    public class MatchmakingData
    {
        public static MatchmakingData Instance { get; private set; }

        public MatchmakingData()
        {
            Instance = this;
        }

        public bool IsActive { get; set; }
        public List<int> ActiveTimeControls { get; set; }
        public List<string> ActiveTimeControlsCategories { get; set; }
    }
}

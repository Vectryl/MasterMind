using Model;
using Newtonsoft.Json;
using System;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MasterMindMobile.ApiClients
{
    public class ViewModelApiClient
    {
        public static ViewModelApiClient Instance { get; private set; }

        private readonly HttpClient _httpClient;

        public ViewModelApiClient(string baseUrl)
        {
            _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            Instance = this;
        }

        public class SimpleSqlParameter
        {
            public string ParameterName { get; set; }
            public object Value { get; set; }
            public SqlDbType DbType { get; set; }
            public int Size { get; set; }
        }

        // GET: GetPreviousGames
        public async Task<GameLogList> GetPreviousGamesAsync(int userID, int amount = 15)
        {
            //return await SendRequestAsync<GameLogList>($"{_httpClient.BaseAddress}/viewmodel/GetPreviousGames/{userID}/{amount}");

            try
            {
                var response = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/viewmodel/GetPreviousGames/{userID}/{amount}");
                string raw = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode) return null;

                GameLogList previousGames = await HandleResponse<GameLogList>(response);

                return previousGames;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        // Helper method for handling responses
        private async Task<T> HandleResponse<T>(HttpResponseMessage response)
        {
            response.EnsureSuccessStatusCode();
            var responseString = await response.Content.ReadAsStringAsync();
            //return JsonConvert.DeserializeObject<T>(responseString);
            return System.Text.Json.JsonSerializer.Deserialize<T>(responseString);
        }
    }
}
using Microsoft.Data.SqlClient;
using Model;
using System.Data;
using System.Net.Http.Headers;
using System.Text.Json;

namespace MasterMindWebBrowserService.ApiClients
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

        // GET: GetUser
        public async Task<User> GetUserAsync(int id)
        {
            return await SendRequestAsync<User>($"{_httpClient.BaseAddress}/viewmodel/GetUser/{id}");
        }

        // GET: GetUserByName
        public async Task<User> GetUserByNameAsync(string name)
        {
            return await SendRequestAsync<User>($"{_httpClient.BaseAddress}/viewmodel/GetUserByName/{name}");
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
            return await SendRequestAsync<GameLogList>($"{_httpClient.BaseAddress}/viewmodel/GetPreviousGames/{userID}/{amount}");
        }

        
        // Helper method for sending requests
        private async Task<T> SendRequestAsync<T>(string url)
        {
            var response = await _httpClient.GetAsync(url);
            return await HandleResponse<T>(response);
        }

        // Helper method for handling responses
        private async Task<T> HandleResponse<T>(HttpResponseMessage response)
        {
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }
    }
}

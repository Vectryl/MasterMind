using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Model;

namespace MasterMindMobile.ServiceClients
{
    public class AccountServiceClient
    {
        public static AccountServiceClient Instance { get; set; }

        private readonly HttpClient _httpClient;
        private readonly string _baseAddress;

        public AccountServiceClient(string baseAddress)
        {
            _baseAddress = baseAddress.TrimEnd('/') + "/rest";

            _httpClient = new HttpClient();

            JsonSerializerOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                WriteIndented = true
            };

            Instance = this;
        }

        public JsonSerializerOptions JsonSerializerOptions { get; set; }

        public async Task<User> GetUserAsync(string sessionToken)
        {
            try
            {
                var response = await _httpClient.GetAsync(
                    $"{_baseAddress}/GetUser/{sessionToken}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }

                return await HandleResponse<User>(response);
            }
            catch (HttpRequestException ex)
            {
                if (ex.Message != "Empty response received")
                    Console.WriteLine($"Network error: {ex.Message} \nNetwork error inner exception: {ex.InnerException}");
                return null;
            }
        }

        public async Task SetIsPlayingAsync(bool isPlaying, string sessionToken)
        {
            var url = $"{_baseAddress}/SetIsPlaying/{sessionToken}" +
                     $"?isPlaying={isPlaying.ToString().ToLower()}";

            var content = new StringContent("", Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            await EnsureSuccess(response);
        }

        public async Task SetIsInQueueAsync(bool isInQueue, string sessionToken)
        {
            var url = $"{_baseAddress}/SetIsInQueue/{sessionToken}" +
                     $"?isInQueue={isInQueue.ToString().ToLower()}";

            var content = new StringContent("", Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            await EnsureSuccess(response);
        }

        public async Task LogoutAsync(string sessionToken)
        {
            var response = await _httpClient.PostAsync(
                $"{_baseAddress}/Logout?sessionToken={sessionToken}",
                new StringContent("", Encoding.UTF8, "application/json"));

            await EnsureSuccess(response);
        }

        private async Task<T> HandleResponse<T>(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new HttpRequestException("Empty response received");
            }

            try
            {
                return JsonConvert.DeserializeObject<T>(content);
            }
            catch (Newtonsoft.Json.JsonException ex)
            {
                throw new HttpRequestException(
                    $"Failed to deserialize response: {content}", ex);
            }
        }

        private async Task EnsureSuccess(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var headers = response.Headers.ToString();
                var requestUri = response.RequestMessage?.RequestUri;

                throw new HttpRequestException(
                    $"Request to {requestUri} failed.\n" +
                    $"Status: {response.StatusCode}\n" +
                    $"Headers: {headers}\n" +
                    $"Content: {content}");
            }
        }
    }

    public class AddUpdatePlayerRequest
    {
        public User User { get; set; }
        public string HashKey { get; set; }
    }
}
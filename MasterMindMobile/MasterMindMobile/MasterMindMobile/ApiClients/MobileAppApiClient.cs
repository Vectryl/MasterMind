using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Threading;

namespace MasterMindMobile.ApiClients
{
    public class MobileAppApiClient
    {
        public static string exMessage = string.Empty;
        public static MobileAppApiClient Instance { get; private set; }

        private HttpClient _httpClient;

        public MobileAppApiClient(string baseUrl)
        {
            _httpClient = CreateClient(baseUrl);
            Instance = this;
        }

        private HttpClient CreateClient(string baseUrl)
        {
            return new HttpClient()
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(1)
            };
        }

        public void ChangeBaseAddress(string baseAddress)
        {
            _httpClient = CreateClient(baseAddress); // Reuse creation logic
        }

        public async Task<bool> IsServerAdress(string address, CancellationToken ct = default)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{address}/api/mobileapp/TestConnection", ct);
                if (!response.IsSuccessStatusCode) return false;

                var responseString = await response.Content.ReadAsStringAsync();
                return responseString == "\"here\"";
            }
            catch (Exception ex)
            {
                lock (exMessage)
                {
                    exMessage = $"{exMessage} {ex.Message}.";
                }
                return false;
            }
        }

        public async Task<bool> UpdateProfile(UpdateProfileRequest request)
        {
            try
            {
                var jsonRequest = JsonConvert.SerializeObject(request);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/mobileapp/UpdateProfile", content);

                if (!response.IsSuccessStatusCode)
                    return false;

                var responseContent = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResponse<int>>(responseContent);
                return result.Data == 0;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
    }
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; }
        public string Error { get; set; }
    }
    public class UpdateProfileRequest
    {
        public string SessionToken { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}

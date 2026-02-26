using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Threading;
using Model;
using System.Net;

namespace MasterMindMobile.ApiClients
{
  public class AccountApiClient
    {
        public static AccountApiClient Instance { get; private set; }

        private readonly HttpClient _httpClient;

        public AccountApiClient(string baseUrl)
        {
            _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            Instance = this;
        }

        public async Task<string> Login(string email, string password)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject($"{email},{password}");
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_httpClient.BaseAddress}/account/Login", content);

                if ((int)response.StatusCode != (int)HttpStatusCode.NotFound)
                    response.EnsureSuccessStatusCode();

                var responseString = await response.Content.ReadAsStringAsync();
                return responseString?.Trim('\"');
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error logging in player: {ex.Message}");
                return null;
            }
        }
        public async Task<Guid?> SignUp(string name, string email, string password)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject($"{name},{email},{password}");
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_httpClient.BaseAddress}/account/SignUp", content);

                response.EnsureSuccessStatusCode();
                var responseString = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<Guid>(responseString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error signing up player: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> UpdateInformation(User user)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(user);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_httpClient.BaseAddress}/account/UpdateInformation", content);

                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error signing up player: {ex.Message}");
                return false;
            }
        }
    }
}

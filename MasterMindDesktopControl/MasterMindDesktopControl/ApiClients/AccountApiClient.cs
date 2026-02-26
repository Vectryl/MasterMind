using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json;
using Model;
using System.Net;
using System.Windows;
using System.Windows.Controls;

namespace MasterMindDesktopControl
{
    class AccountApiClient
    {
        private static Lazy<HttpClient> _httpClient = StaticElements.httpClient;

        public static async Task<string?> Login(string email, string password, Page page)
        {
            try
            {
                var owner = Window.GetWindow(page);
                var jsonContent = JsonConvert.SerializeObject($"{email},{password}");
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.Value.PostAsync($"{_httpClient.Value.BaseAddress}/api/account/Login", content);

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return null;

                response.EnsureSuccessStatusCode();

                return (await response.Content.ReadAsStringAsync()).Trim('\"');
            }
            catch (Exception ex)
            {
                Window.GetWindow(page)?.Dispatcher.Invoke(() =>
                {
                    MessageBox.Show(Window.GetWindow(page),
                        $"Login error: {ex.Message}",
                        "Error",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                });
                return null;
            }
        }

        public static async Task<User> GetUserAsync()
        {
            return await GetUserAsync(StaticElements.sessionToken);
        }
        public static async Task<User> GetUserAsync(string sessionToken)
        {
            try
            {
                var response = await _httpClient.Value.GetAsync(
                    $"{_httpClient.Value.BaseAddress}/AccountService/rest/GetUser/{sessionToken}");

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

        public static async Task<string> LogoutAsync()
        {
            string sessionToken = StaticElements.sessionToken;
            try
            {
                var response = await _httpClient.Value.GetAsync($"{_httpClient.Value.BaseAddress}/account/Logout/{sessionToken}");

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error logging out: {ex.Message}");
                return "Failed to log out";
            }
        }

        private static async Task<T> HandleResponse<T>(HttpResponseMessage response)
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
    }
}

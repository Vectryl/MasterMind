using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Model;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;

namespace MasterMindDesktopControl
{
    public class DesktopControlAppApiClient
    {
        private static Lazy<HttpClient> _httpClient = StaticElements.httpClient;
        private static string _controllerRoute = "/api/admin";

        /// <summary>
        /// Retrieves a user by ID.
        /// </summary>
        public static async Task<User> GetUserAsync(int id)
        {
            var requestDto = new
            {
                Id = id,
                SessionToken = StaticElements.sessionToken
            };

            var jsonContent = JsonConvert.SerializeObject(requestDto);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.Value.PostAsync($"{_httpClient.Value.BaseAddress}{_controllerRoute}/GetUser", content);
                response.EnsureSuccessStatusCode();
                var responseString = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<User>(responseString);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in GetUserAsync: {ex}");
                return null;
            }
        }

        /// <summary>
        /// Retrieves a user by name.
        /// </summary>
        public static async Task<User> GetUserByNameAsync(string name)
        {
            var requestDto = new
            {
                Name = name,
                SessionToken = StaticElements.sessionToken
            };

            var jsonContent = JsonConvert.SerializeObject(requestDto);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.Value.PostAsync($"{_httpClient.Value.BaseAddress}{_controllerRoute}/GetUserByName", content);
                response.EnsureSuccessStatusCode();
                var responseString = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<User>(responseString);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in GetUserByNameAsync: {ex}");
                return null;
            }
        }

        /// <summary>
        /// Retrieves users by id range.
        /// </summary>
        public static async Task<UserList> GetUsersByRangeAsync(int startID, int endID)
        {
            var requestDto = new
            {
                SessionToken = StaticElements.sessionToken,
                StartID = startID,
                EndID = endID
            };

            var jsonContent = JsonConvert.SerializeObject(requestDto);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.Value.PostAsync($"{_httpClient.Value.BaseAddress}{_controllerRoute}/GetUsersByRange", content);
                response.EnsureSuccessStatusCode();
                var responseString = await response.Content.ReadAsStringAsync();

                return JsonConvert.DeserializeObject<UserList>(responseString);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in GetUsersByRangeAsync: {ex}");
                return null;
            }
        }

        /// <summary>
        /// Inserts a new user.
        /// </summary>
        public static async Task<int> InsertUserAsync(User user)
        {
            var requestDto = new
            {
                User = user,
                SessionToken = StaticElements.sessionToken
            };

            var jsonContent = JsonConvert.SerializeObject(requestDto);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            try
            {
                var response = await _httpClient.Value.PostAsync($"{_httpClient.Value.BaseAddress}{_controllerRoute}/InsertUser", content);
                response.EnsureSuccessStatusCode();
                var responseString = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<int>(responseString);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in InsertUserAsync: {ex}");
                return -1;
            }
        }

        /// <summary>
        /// Updates an existing user.
        /// </summary>
        public static async Task<string> UpdateUserAsync(User user)
        {
            var requestDto = new
            {
                User = user,
                SessionToken = StaticElements.sessionToken
            };

            var jsonContent = JsonConvert.SerializeObject(requestDto);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            try
            {
                var response = await _httpClient.Value.PutAsync($"{_httpClient.Value.BaseAddress}{_controllerRoute}/UpdateUser", content);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in UpdateUserAsync: {ex}");
                return $"Error updating user: {ex.Message}";
            }
        }

        /// <summary>
        /// Updates a user's Elo rating.
        /// </summary>
        public static async Task<string> UpdateUserEloAsync(User user, int timeControl)
        {
            var requestDto = new
            {
                User = user,
                TimeControl = timeControl,
                SessionToken = StaticElements.sessionToken
            };

            var jsonContent = JsonConvert.SerializeObject(requestDto);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            try
            {
                var response = await _httpClient.Value.PutAsync($"{_httpClient.Value.BaseAddress}{_controllerRoute}/UpdateUserElo", content);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in UpdateUserEloAsync: {ex}");
                return $"Error updating user Elo: {ex.Message}";
            }
        }

        /// <summary>
        /// Starts the matchmaking process.
        /// </summary>
        public static async Task<string> MatchmakingStartAsync()
        {
            // The API expects a session token as a JSON string.
            var jsonContent = JsonConvert.SerializeObject(StaticElements.sessionToken);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            try
            {
                var response = await _httpClient.Value.PostAsync($"{_httpClient.Value.BaseAddress}{_controllerRoute}/MatchmakingStart", content);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in MatchmakingStartAsync: {ex}");
                return $"Error starting matchmaking: {ex.Message}";
            }
        }

        /// <summary>
        /// Stops the matchmaking process.
        /// </summary>
        public static async Task<string> MatchmakingStopAsync()
        {
            // The API expects a session token as a JSON string.
            var jsonContent = JsonConvert.SerializeObject(StaticElements.sessionToken);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            try
            {
                var response = await _httpClient.Value.PostAsync($"{_httpClient.Value.BaseAddress}{_controllerRoute}/MatchmakingStop", content);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in MatchmakingStopAsync: {ex}");
                return $"Error stopping matchmaking: {ex.Message}";
            }
        }
    }
}

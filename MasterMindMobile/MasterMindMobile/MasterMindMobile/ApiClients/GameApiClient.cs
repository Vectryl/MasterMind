using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Threading;
using Model;

namespace MasterMindMobile.ApiClients
{
    public class GameApiClient
    {
        public static GameApiClient Instance { get; private set; }

        private readonly HttpClient _httpClient;

        public GameApiClient(string baseUrl)
        {
            _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            Instance = this;
        }

        public async Task<GameLog> GetGameAsync(string sessionToken)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/game/Get/{sessionToken}");

                response.EnsureSuccessStatusCode();
                var responseString = await response.Content.ReadAsStringAsync();
                return System.Text.Json.JsonSerializer.Deserialize<GameLog>(responseString);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving game: {ex.Message}");
                return null;
            }
        }

        public async Task<string> AddGameAsync(GameLog game)
        {
            try
            {
                var options = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = null,
                    WriteIndented = true,
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                };
                var jsonContent = System.Text.Json.JsonSerializer.Serialize(game, options);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_httpClient.BaseAddress}/game/AddGame", content);

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding game: {ex.Message}");
                return "Error";
            }
        }

        private static char[] trimChars = new char[] { '\\', '\"' };
        public async Task<string> UpdatePlayerAsync(string sessionToken, GameTurn turn)
        {
            try
            {
                UpdatePlayerRequest request = new UpdatePlayerRequest();
                request.SessionToken = sessionToken;
                request.Turn = turn;

                var options = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = null, // Use PascalCase
                    WriteIndented = true,
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                };

                var jsonContent = System.Text.Json.JsonSerializer.Serialize(request, options);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_httpClient.BaseAddress}/game/UpdatePlayer", content);

                response.EnsureSuccessStatusCode();
                return (await response.Content.ReadAsStringAsync()).Trim(trimChars);
            }
            catch
            {
                //Console.WriteLine($"Error updating player: {ex.Message}");
                return "Error";
            }
        }

        public async Task<string> UpdateBotAsync(string sessionToken, GameTurn turn)
        {
            try
            {
                UpdateBotRequest request = new UpdateBotRequest();
                request.SessionToken = sessionToken;
                request.Turn = turn;

                var options = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = null, // Use PascalCase
                    WriteIndented = true,
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                };

                var jsonContent = System.Text.Json.JsonSerializer.Serialize(request, options);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_httpClient.BaseAddress}/game/UpdateBot", content);

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating bot: {ex.Message}");
                return "Error";
            }
        }

        public async Task<string> FinishGameAsync(string sessionToken)
        {
            try
            {
                var options = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = null, // Use PascalCase
                    WriteIndented = true,
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                };

                var jsonContent = System.Text.Json.JsonSerializer.Serialize(sessionToken, options);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_httpClient.BaseAddress}/game/FinishGame", content);

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error finishing game: {ex.Message}");
                return "Error";
            }
        }

        public async Task<string> EndAsync(string sessionToken)
        {
            try
            {
                var options = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = null, // Use PascalCase
                    WriteIndented = true,
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                };

                var jsonContent = System.Text.Json.JsonSerializer.Serialize(sessionToken, options);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_httpClient.BaseAddress}/game/End", content);

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error ending player's match: {ex.Message}");
                return "Error";
            }
        }

        public async Task<string> ForfeitAsync(string sessionToken)
        {
            try
            {
                var options = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNamingPolicy = null, // Use PascalCase
                    WriteIndented = true,
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                };

                var jsonContent = System.Text.Json.JsonSerializer.Serialize(sessionToken, options);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_httpClient.BaseAddress}/game/Forfeit", content);

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error forfieting match: {ex.Message}");
                return "Error";
            }
        }
    }

    public class UpdatePlayerRequest
    {
        public string SessionToken { get; set; }
        public GameTurn Turn { get; set; }
    }

    public class UpdateBotRequest
    {
        public string SessionToken { get; set; }
        public GameTurn Turn { get; set; }
    }
}

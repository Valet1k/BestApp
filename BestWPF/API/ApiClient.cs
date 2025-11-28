using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace BestWPF.API
{
    public static class ApiClient
    {
        private static readonly HttpClient _httpClient;
        private static string _baseUrl = string.Empty;

        static ApiClient()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        public static void Initialize(string baseUrl)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new ArgumentException("Base URL cannot be null or empty.", nameof(baseUrl));

            _baseUrl = baseUrl.TrimEnd('/');
        }

        private static void CheckInitialized()
        {
            if (string.IsNullOrEmpty(_baseUrl))
                throw new InvalidOperationException("ApiClient is not initialized. Call Initialize() first.");
        }

        public static async Task<T> GetTAsync<T>(string endpoint)
        {
            CheckInitialized();

            var response = await _httpClient.GetAsync($"{_baseUrl}/{endpoint}");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(content))
                return default;

            return JsonSerializer.Deserialize<T>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });
        }

        public static async Task<T> PostAsync<T>(string endpoint, object data)
        {
            CheckInitialized();

            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_baseUrl}/{endpoint}", content);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return default;
            }

            if (!response.IsSuccessStatusCode)
            {
                // Можно логировать ошибку или обработать ее специфично
                return default; // или кинуть свою ошибку, или вернуть null
            }

            var responseContent = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(responseContent))
                return default;

            return JsonSerializer.Deserialize<T>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });
        }


        public static async Task PutAsync(string endpoint, object data)
        {
            CheckInitialized();

            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{_baseUrl}/{endpoint}", content);
            response.EnsureSuccessStatusCode();
        }

        public static async Task<bool> DeleteAsync(string endpoint)
        {
            CheckInitialized();

            var response = await _httpClient.DeleteAsync($"{_baseUrl}/{endpoint}");
            return response.IsSuccessStatusCode;
        }
    }
}

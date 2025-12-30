using HRChatBot.Enums;
using HRChatBot.Models;
using OpenAI.Chat;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace HRChatBot.Services
{
    public class OpenAIService
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint;
        private readonly string _apiKey;

        public OpenAIService(IConfiguration config)
        {
            _httpClient = new HttpClient();
            _endpoint = config["AzureOpenAI:Endpoint"] ?? throw new ArgumentNullException(nameof(config), "AzureOpenAI:Endpoint is not configured.");
            _apiKey = config["AzureOpenAI:ApiKey"] ?? throw new ArgumentNullException(nameof(config), "AzureOpenAI:ApiKey is not configured.");
        }

        public async Task<string> GetChatResponseAsync(string prompt)
        {
            var payload = new
            {
                model = "gpt-4o", // or whatever your API expects
                messages = new[]
                {
                    new { role = "system", content = "You are a helpful assistant" },
                    new { role = "user", content = prompt }
                },
                temperature = 0.7,
                max_tokens = 256,
                top_p = 0.6,
                frequency_penalty = 0.7
            };

            var request = new HttpRequestMessage(HttpMethod.Post, _endpoint)
            {
                Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
            };
            
            request.Headers.Add("api-key", _apiKey);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            using JsonDocument doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            
            var content = root
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return content ?? "No response received";
        }
    }
}

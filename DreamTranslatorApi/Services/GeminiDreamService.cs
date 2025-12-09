using Microsoft.Extensions.Configuration;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DreamTranslatorApi.Services
{
    public class GeminiDreamService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public GeminiDreamService(IConfiguration config, HttpClient httpClient)
        {
            _apiKey = config["Gemini:ApiKey"] ?? throw new Exception("Gemini API key missing!");
            _httpClient = httpClient;
        }

        public async Task<string> GetDreamInterpretationAsync(string dreamText)
        {
            // ✅ Güncel ve desteklenen model: gemini-2.0-flash
            string url =
                $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={_apiKey}";

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new
                            {
                                text =
                                    "Give a short dream interpretation in English. Keep it **max 3 short paragraphs**. " +
                                    "Explain only symbolic meaning, emotions, and possible subconscious themes. " +
                                    "Avoid over-explaining or listing dozens of possibilities.\n\nDream: " + dreamText
                            }
                        }
                    }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                return $"Gemini request failed: {response.StatusCode}. Response: {errorBody}";
            }

            var responseJson = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(responseJson);

            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return text ?? "No interpretation returned.";
        }
    }
}

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Linq;

namespace DreamTranslatorApi.Services
{
    public class OpenAiDreamService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public OpenAiDreamService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["OpenAI:ApiKey"]
                      ?? throw new InvalidOperationException("OpenAI API key is not configured.");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        private record ChatMessage(string role, string content);
        private record ChatRequest(string model, ChatMessage[] messages);
        private record ChatChoice(int index, ChatMessage message);
        private record ChatResponse(ChatChoice[] choices);

        /// <summary>
        /// Always returns an English interpretation of the given dream text.
        /// </summary>
        public async Task<string> GetDreamInterpretationAsync(string dreamText)
        {
            var systemPrompt =
                "You are a professional dream analyst. " +
                "You interpret dreams using basic psychological ideas and symbolic meaning. " +
                "Your tone is calm, neutral, and non-judgmental. " +
                "Keep your answer clear, structured, and no longer than 2–3 short paragraphs.";

            var userPrompt =
                $"Here is the dream:\n\"{dreamText}\"\n\n" +
                "Please interpret this dream in English. Focus on possible emotions, " +
                "recurring symbols, and underlying themes. Avoid giving any medical, " +
                "legal, or financial advice. Be gentle and realistic.";

            var request = new ChatRequest(
                model: "gpt-4.1-mini",
                messages: new[]
                {
                    new ChatMessage("system", systemPrompt),
                    new ChatMessage("user", userPrompt)
                }
            );

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);

            // ✅ Graceful handling for 429 (rate limit)
            if ((int)response.StatusCode == 429)
            {
                return "The interpretation service is temporarily unavailable because the API rate limit was reached. " +
                    "The dream was saved successfully, but no automatic interpretation is available right now.";
            }

            // Other errors: still throw
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var chatResponse = JsonSerializer.Deserialize<ChatResponse>(responseJson, options);

            var message = chatResponse?.choices?.FirstOrDefault()?.message?.content;
            return message ?? "No interpretation available.";
        }
    }
}
using System.Net.Http.Headers;
using System.Text.Json;

namespace StudyBrew.Services
{
    public class AISummarizeService
    {
        private readonly IConfiguration _config;

        public AISummarizeService(IConfiguration config)
        {
            _config = config;
        }

        public async Task<(bool success, string message, int? retryAfter)> GetSummaryAsync(string input)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _config["OpenAI:ApiKey"]);

            var body = new
            {
                model = "gpt-4o-mini", // use mini model to reduce rate limit errors
                messages = new[]
                {
                    new { role = "system", content = "You are an AI that summarizes study notes. Return clear bullet points." },
                    new { role = "user", content = $"Summarize these study notes:\n{input}" }
                }
            };

            var response = await client.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", body);

            if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                // Get retry-after header (if present)
                int? retryAfter = null;
                if (response.Headers.TryGetValues("Retry-After", out var values))
                {
                    if (int.TryParse(values.FirstOrDefault(), out var seconds))
                    {
                        retryAfter = seconds;
                    }
                }

                return (false, "⚠️ Too many requests. Please wait before trying again.", retryAfter);
            }

            response.EnsureSuccessStatusCode();

            var resultJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(resultJson);
            var summary = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return (true, summary ?? "⚠️ No summary generated.", null);
        }
    }
}

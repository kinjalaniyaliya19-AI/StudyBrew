using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace StudyBrew.Controllers
{
    public class AIChatController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public AIChatController(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ask([FromBody] JsonElement payload)
        {
            var userMessage = payload.GetProperty("message").GetString();

            var client = _httpClientFactory.CreateClient();

            // ✅ Gemini official v1 endpoint
            var endpoint = $"https://generativelanguage.googleapis.com/v1/models/gemini-1.5-pro:generateContent?key={_config["Gemini:ApiKey"]}";

            var geminiPayload = new
            {
                contents = new[]
                {
                    new {
                        parts = new[]
                        {
                            new { text = userMessage }
                        }
                    }
                }
            };

            var content = new StringContent(JsonSerializer.Serialize(geminiPayload), Encoding.UTF8, "application/json");

            var response = await client.PostAsync(endpoint, content);

            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return BadRequest(new { answer = $"API Error: {json}" });
            }

            using var doc = JsonDocument.Parse(json);

            var answer = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return Json(new { answer });
        }
    }
}

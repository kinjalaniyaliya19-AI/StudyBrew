using Microsoft.AspNetCore.Mvc;
using StudyBrew.Services;

namespace StudyBrew.Controllers
{
    public class AISummarizeController : Controller
    {
        private readonly AISummarizeService _aiHelper;

        public AISummarizeController(AISummarizeService aiHelper)
        {
            _aiHelper = aiHelper;
        }

        [HttpGet]
        public IActionResult SummarizeNotes()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SummarizeNotes(string notes)
        {
            if (string.IsNullOrWhiteSpace(notes))
            {
                ViewBag.Summary = "⚠️ Please enter some notes to summarize.";
                return View();
            }

            var (success, message, retryAfter) = await _aiHelper.GetSummaryAsync(notes);

            if (!success && retryAfter.HasValue)
            {
                ViewBag.Summary = $"{message} ⏳ Try again in {retryAfter.Value} seconds.";
                ViewBag.RetryAfter = retryAfter.Value;
                return View();
            }

            ViewBag.Summary = message;
            return View();
        }
    }
}

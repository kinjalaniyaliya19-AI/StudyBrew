using Microsoft.AspNetCore.Mvc;
using StudyBrew.Services;

namespace StudyBrew.Controllers
{
    public class AIHelperController : Controller
    {
        private readonly MoodDetectionService _moodService;

        public AIHelperController(MoodDetectionService moodService)
        {
            _moodService = moodService;
        }

        [HttpPost]
        public IActionResult CheckMood(string mood)
        {
            // ✅ Use the updated method name:
            var result = _moodService.GetSuggestion(mood);

            TempData["Advice"] = result;

            // ✅ Make sure this redirects to the right Index:
            return RedirectToAction("Index", "Dashboard");
        }
    }
}

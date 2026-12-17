using Microsoft.AspNetCore.Mvc;
using StudyBrew.Data;
using StudyBrew.Models;
using StudyBrew.Services;

namespace StudyBrew.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly MoodDetectionService _moodService;

        public DashboardController(ApplicationDbContext db, MoodDetectionService moodService)
        {
            _db = db;
            _moodService = moodService;
        }

        [HttpPost]
        public IActionResult CheckMood(string userInput)
        {
            string suggestion = _moodService.GetSuggestion(userInput);
            TempData["Advice"] = suggestion;
            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Auth");
            }

            var user = _db.Users.FirstOrDefault(u => u.Id == int.Parse(userId));

            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            return View("~/Views/Home/Index.cshtml", user);
        }
    }
}

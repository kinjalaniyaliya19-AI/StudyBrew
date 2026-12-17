using Microsoft.AspNetCore.Mvc;
using StudyBrew.Data;

namespace StudyBrew.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Login", "Auth");

            var userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);

            return View(user);
        }

        public IActionResult ProgressReport()
        {
            int userId = int.Parse(HttpContext.Session.GetString("UserId")!);

            var sessions = _context.FocusSessions
                .Where(s => s.UserId == userId)
                .OrderBy(s => s.StartTime)
                .ToList();

            return View(sessions);
        }

        //  Leaderboard Action
        public IActionResult Leaderboard()
        {
            var topUsers = _context.Users
                .OrderByDescending(u => u.TotalFocusMinutes)
                .Take(10)
                .ToList();

            return View(topUsers);
        }

        // View another user's profile
        public IActionResult Profile(int userId)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return NotFound();

            var rooms = _context.RoomMembers
                .Where(rm => rm.UserId == userId)
                .Select(rm => rm.Room)
                .Distinct()
                .ToList();

            var sessions = _context.FocusSessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.StartTime)
                .Take(20)
                .ToList();

            ViewBag.Rooms = rooms;
            ViewBag.Sessions = sessions;

            return View(user);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}

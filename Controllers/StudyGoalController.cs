using Microsoft.AspNetCore.Mvc;
using StudyBrew.Data;
using StudyBrew.Models;
using System.Linq;

namespace StudyBrew.Controllers
{
    public class StudyGoalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudyGoalController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            int userId = int.Parse(HttpContext.Session.GetString("UserId") ?? "0");
            var goals = _context.StudyGoals.Where(g => g.UserId == userId).ToList();
            return View(goals);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(StudyGoal goal)
        {
            int userId = int.Parse(HttpContext.Session.GetString("UserId") ?? "0");
            goal.UserId = userId;

            if (ModelState.IsValid)
            {
                _context.StudyGoals.Add(goal);
                _context.SaveChanges();
                TempData["Success"] = "✅ Goal added successfully!";
                return RedirectToAction("Index");
            }

            return View(goal);
        }

        public IActionResult MarkComplete(int id)
        {
            var goal = _context.StudyGoals.FirstOrDefault(g => g.Id == id);
            if (goal != null)
            {
                goal.IsCompleted = true;
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}

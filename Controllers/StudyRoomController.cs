using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using StudyBrew.Data;
using StudyBrew.Models;
using System.Linq;

namespace StudyBrew.Controllers
{
    public class StudyRoomController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudyRoomController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Login", "Auth");

            return View();
        }

        [HttpPost]
        public IActionResult Create(StudyRoom room)
        {
            if (ModelState.IsValid)
            {
                var userId = int.Parse(HttpContext.Session.GetString("UserId") ?? "0");
                room.HostUserId = userId;
                room.CreatedAt = DateTime.Now;

                _context.StudyRooms.Add(room);
                _context.SaveChanges();

                return RedirectToAction("Index", "Home");
            }

            return View(room);
        }

        public IActionResult Join()
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Login", "Auth");

            var rooms = _context.StudyRooms.ToList();
            return View(rooms);
        }

        [HttpPost]
        public IActionResult JoinRoom(int roomId)
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Login", "Auth");

            int userId = int.Parse(HttpContext.Session.GetString("UserId")!);

            bool alreadyJoined = _context.RoomMembers.Any(rm => rm.RoomId == roomId && rm.UserId == userId);
            if (!alreadyJoined)
            {
                var roomMember = new RoomMember
                {
                    RoomId = roomId,
                    UserId = userId
                };
                _context.RoomMembers.Add(roomMember);
                _context.SaveChanges();
            }

            return RedirectToAction("RoomLobby", new { roomId });
        }

        public IActionResult RoomLobby(int roomId)
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Login", "Auth");

            var room = _context.StudyRooms.FirstOrDefault(r => r.Id == roomId);
            if (room == null)
                return NotFound();

            var members = _context.RoomMembers
                .Where(rm => rm.RoomId == roomId)
                .Select(rm => rm.User)
                .ToList();

            var sessions = _context.FocusSessions
                .Where(s => s.RoomId == roomId && s.DurationSeconds > 0)
                .OrderByDescending(s => s.StartTime)
                .Take(10)
                .ToList();

            // ✅ Get current user from Session & Users table
            int userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var currentUser = _context.Users.FirstOrDefault(u => u.Id == userId)?.Username ?? "Anonymous";

            ViewBag.Members = members;
            ViewBag.Sessions = sessions;
            ViewBag.CurrentUser = currentUser;
            ViewBag.CurrentUserId = userId;

            return View(room);
        }

        [HttpPost]
        public IActionResult StartFocus([FromBody] StartFocusDto data)
        {
            int userId = int.Parse(HttpContext.Session.GetString("UserId")!);

            var session = new FocusSession
            {
                RoomId = data.RoomId,
                UserId = userId,
                StartTime = DateTime.Now
            };

            _context.FocusSessions.Add(session);
            _context.SaveChanges();

            return Json(new { sessionId = session.Id, startTime = session.StartTime });
        }

        [HttpPost]
        public IActionResult EndFocus([FromBody] EndFocusDto data)
        {
            var session = _context.FocusSessions.FirstOrDefault(s => s.Id == data.SessionId);
            if (session == null)
                return NotFound();

            session.EndTime = DateTime.Now;
            int durationSeconds = (int)(session.EndTime - session.StartTime).TotalSeconds;
            session.DurationSeconds = durationSeconds;

            var user = _context.Users.FirstOrDefault(u => u.Id == session.UserId);
            if (user != null)
            {
                user.TotalFocusMinutes += durationSeconds / 60;

                if (user.LastFocusDate?.Date == DateTime.Now.Date.AddDays(-1))
                    user.FocusStreak += 1;
                else if (user.LastFocusDate?.Date != DateTime.Now.Date)
                    user.FocusStreak = 1;

                user.LastFocusDate = DateTime.Now;
            }

            _context.SaveChanges();

            return Json(new
            {
                success = true,
                durationMinutes = durationSeconds / 60,
                durationSeconds = durationSeconds % 60
            });
        }

        [HttpPost]
        public IActionResult SendChatMessage([FromBody] ChatMessage data)
        {
            data.SentAt = DateTime.Now;
            _context.ChatMessages.Add(data);
            _context.SaveChanges();
            return Json(new { success = true });
        }

        [HttpGet]
        public IActionResult GetMessages(int roomId)
        {
            var messages = _context.ChatMessages
                .Where(m => m.RoomId == roomId)
                .OrderByDescending(m => m.SentAt)
                .Take(30)
                .OrderBy(m => m.SentAt)
                .ToList();

            return Json(messages);
        }

        // ✅ NEW: Profile Page
        public IActionResult Profile(int userId)
        {
            var user = _context.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
                return NotFound();

            var sessions = _context.FocusSessions
                .Where(s => s.UserId == userId && s.DurationSeconds > 0)
                .OrderByDescending(s => s.StartTime)
                .ToList();

            var joinedRooms = _context.RoomMembers
                .Where(rm => rm.UserId == userId)
                .Select(rm => rm.Room)
                .Distinct()
                .ToList();

            var model = new UserProfileViewModel
            {
                Id = user.Id,
                Username = user.Username,
                ProfileImageUrl = user.ProfileImageUrl,
                FocusStreak = user.FocusStreak,
                TotalFocusMinutes = user.TotalFocusMinutes,
                TotalSessions = sessions.Count,
                LastRoomId = joinedRooms.OrderByDescending(r => r.Id).FirstOrDefault()?.Id ?? 0,
                Sessions = sessions,
                JoinedRooms = joinedRooms
            };

            return View("Profile", model);
        }

        // DTO classes
        public class StartFocusDto
        {
            public int RoomId { get; set; }
        }

        public class EndFocusDto
        {
            public int SessionId { get; set; }
        }
    }
}

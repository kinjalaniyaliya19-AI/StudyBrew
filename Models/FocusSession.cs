using System;

namespace StudyBrew.Models
{
    public class FocusSession
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public int UserId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int DurationSeconds { get; set; }
        public int DurationMinutes => DurationSeconds / 60;

        public User? User { get; set; }
        public StudyRoom? Room { get; set; }
    }

}

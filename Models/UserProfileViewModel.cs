namespace StudyBrew.Models
{
    using System;
    using System.Collections.Generic;

    public class UserProfileViewModel
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string? ProfileImageUrl { get; set; }

        public int FocusStreak { get; set; }
        public int TotalFocusMinutes { get; set; }
        public int TotalSessions { get; set; }
        public int? LastRoomId { get; set; }
        public List<FocusSession> Sessions { get; set; } = new List<FocusSession>();

        public List<StudyRoom> JoinedRooms { get; set; } = new List<StudyRoom>();
    }
}

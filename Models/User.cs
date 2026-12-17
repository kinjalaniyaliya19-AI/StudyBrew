namespace StudyBrew.Models
{
    public class User
    {
        public int Id { get; set; }

        public required string Username { get; set; }
        public string Email { get; set; } 
        public string Password { get; set; } 
        public string? ProfileImageUrl { get; set; }
        public int FocusStreak { get; set; }
        public int TotalFocusMinutes { get; set; }
        public DateTime? LastFocusDate { get; set; }
        

    }

}



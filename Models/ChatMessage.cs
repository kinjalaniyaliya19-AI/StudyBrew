using System;
using System.ComponentModel.DataAnnotations;

namespace StudyBrew.Models
{
    public class ChatMessage
    {
        [Key]
        public int Id { get; set; }

        // If your StudyRoom primary key is int, keep int. If it's a string code, change to string.
        [Required]
        public int RoomId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public bool IsBot { get; set; } = false;
    }
}

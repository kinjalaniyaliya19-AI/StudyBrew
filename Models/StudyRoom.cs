using StudyBrew.Models;
using System.ComponentModel.DataAnnotations;

namespace StudyBrew.Models
{
    public class StudyRoom
    {
        public int Id { get; set; }

        [Required]
        public string RoomName { get; set; } = string.Empty;

        public int HostUserId { get; set; }
        public User? HostUser { get; set; }

        public DateTime CreatedAt { get; set; }

        public ICollection<RoomMember> RoomMembers { get; set; } = new List<RoomMember>();
    }
}

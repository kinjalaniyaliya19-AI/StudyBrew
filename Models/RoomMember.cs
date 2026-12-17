using StudyBrew.Models;

public class RoomMember
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int UserId { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.Now;

    public StudyRoom? Room { get; set; }
    public User? User { get; set; }

}

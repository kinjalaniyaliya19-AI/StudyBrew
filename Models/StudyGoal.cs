namespace StudyBrew.Models
{
    public class StudyGoal
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string GoalTitle { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime DueDate { get; set; }
        public bool IsCompleted { get; set; } = false;
    }
}

namespace PersonalAssistant.Core.Models
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }

    public class DailyRoutine : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public TimeOnly? Time { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class LearningGoal : BaseEntity
    {
        public int? ProblemId { get; set; }
        public string ProblemTitle { get; set; } = string.Empty;
        public string? Difficulty { get; set; } // easy, medium, hard
        public string Status { get; set; } = "pending"; // pending, solving, solved
        public string? SolutionUrl { get; set; }
    }

    public class CalendarEvent : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string? Description { get; set; }
    }

    public class Reminder : BaseEntity
    {
        public string Message { get; set; } = string.Empty;
        public DateTime ScheduledTime { get; set; }
        public string RecipientEmail { get; set; } = string.Empty;
        public string Status { get; set; } = "pending"; // pending, sent, failed
    }
}

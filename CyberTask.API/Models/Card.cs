namespace CyberTask.API.Models;

public enum CardPriority { Low, Medium, High, Critical }

public class Card
{
    public int Id { get; set; }
    public int ColumnId { get; set; }
    public int? SprintId { get; set; }
    public int? AssigneeId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public CardPriority Priority { get; set; } = CardPriority.Medium;
    public int StoryPoints { get; set; }
    public int Order { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }

    public Column Column { get; set; } = null!;
    public Sprint? Sprint { get; set; }
    public User? Assignee { get; set; }
    public ICollection<Comment> Comments { get; set; } = [];
    public ICollection<Attachment> Attachments { get; set; } = [];
    public ICollection<BoardActivity> Activities { get; set; } = [];
}

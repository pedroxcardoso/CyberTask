namespace CyberTask.API.Models;

public enum ActivityType
{
    CardCreated, CardMoved, CardDeleted,
    CommentAdded, CommentDeleted,
    SprintCreated, SprintClosed,
    UserJoined, AssigneeChanged
}

public class BoardActivity
{
    public int Id { get; set; }
    public int BoardId { get; set; }
    public int UserId { get; set; }
    public int? CardId { get; set; }
    public ActivityType Type { get; set; }
    public string Payload { get; set; } = "{}"; // JSON
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Board Board { get; set; } = null!;
    public User User { get; set; } = null!;
    public Card? Card { get; set; }
}

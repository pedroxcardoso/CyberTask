namespace CyberTask.API.Models;

public class Comment
{
    public int Id { get; set; }
    public int CardId { get; set; }
    public int AuthorId { get; set; }
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EditedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Card Card { get; set; } = null!;
    public User Author { get; set; } = null!;
}

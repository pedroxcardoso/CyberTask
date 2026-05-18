namespace CyberTask.API.Models;

public class Board
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string Theme { get; set; } = "classic"; // classic | tokyo | synthwave
    public int OwnerId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }

    public User Owner { get; set; } = null!;
    public ICollection<BoardUser> Members { get; set; } = [];
    public ICollection<Column> Columns { get; set; } = [];
    public ICollection<Sprint> Sprints { get; set; } = [];
    public ICollection<BoardActivity> Activities { get; set; } = [];
}

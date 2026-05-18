namespace CyberTask.API.Models;

public enum BoardRole { Member, Admin, Owner }

public class BoardUser
{
    public int Id { get; set; }
    public int BoardId { get; set; }
    public int UserId { get; set; }
    public BoardRole Role { get; set; } = BoardRole.Member;
    public DateTime InvitedAt { get; set; } = DateTime.UtcNow;
    public DateTime? AcceptedAt { get; set; }
    public string? InviteToken { get; set; }

    public Board Board { get; set; } = null!;
    public User User { get; set; } = null!;
}

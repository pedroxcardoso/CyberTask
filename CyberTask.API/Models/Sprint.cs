namespace CyberTask.API.Models;

public enum SprintStatus { Planning, Active, Closed }

public class Sprint
{
    public int Id { get; set; }
    public int BoardId { get; set; }
    public string Name { get; set; } = "";
    public string? Goal { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public SprintStatus Status { get; set; } = SprintStatus.Planning;
    public int TotalPoints { get; set; }

    public Board Board { get; set; } = null!;
    public ICollection<Card> Cards { get; set; } = [];
}

namespace CyberTask.API.Models;

public class Column
{
    public int Id { get; set; }
    public int BoardId { get; set; }
    public string Name { get; set; } = "";
    public int Order { get; set; }
    public string? Color { get; set; }
    public int? WipLimit { get; set; }

    public Board Board { get; set; } = null!;
    public ICollection<Card> Cards { get; set; } = [];
}

namespace CyberTask.API.DTOs.Cards;

public record CreateCardRequest(string Title, string? Description,
    string Priority = "Medium", int StoryPoints = 0, DateTime? DueDate = null, int? AssigneeId = null);

public record UpdateCardRequest(string Title, string? Description,
    string Priority, int StoryPoints, DateTime? DueDate, int? AssigneeId, int? SprintId);

public record MoveCardRequest(int ToColumnId, int NewOrder);

public record CardDto(int Id, int ColumnId, int? SprintId, int? AssigneeId,
    string Title, string? Description, string Priority, int StoryPoints,
    int Order, DateTime? DueDate, DateTime CreatedAt, string? AssigneeName);

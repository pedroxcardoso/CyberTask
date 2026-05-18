namespace CyberTask.API.DTOs.Sprints;

public record CreateSprintRequest(string Name, string? Goal, DateTime StartDate, DateTime EndDate);
public record SprintDto(int Id, string Name, string? Goal, DateTime StartDate, DateTime EndDate,
    string Status, int TotalPoints, int BoardId);
public record BurndownPointDto(DateTime Day, int IdealPoints, int? ActualPoints);

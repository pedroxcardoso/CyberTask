using CyberTask.API.Data;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.CQRS.Queries;

public record AnalyticsDashboardDto(
    int CompletedCardsThisWeek,
    double SprintVelocity,
    int ActiveUsersToday,
    List<ColumnTimeDto> AverageTimePerColumn);

public record ColumnTimeDto(int ColumnId, string ColumnName, double AverageDays);

public class GetAnalyticsQuery(AppDbContext db)
{
    public async Task<AnalyticsDashboardDto> ExecuteAsync(int userId)
    {
        var weekStart = DateTime.UtcNow.Date.AddDays(-7);
        var todayStart = DateTime.UtcNow.Date;

        var boardIds = await db.BoardUsers
            .Where(bu => bu.UserId == userId && bu.AcceptedAt != null)
            .Select(bu => bu.BoardId)
            .ToListAsync();

        var completedThisWeek = await db.BoardActivities
            .Where(a => boardIds.Contains(a.BoardId) && a.Type == Models.ActivityType.CardMoved
                        && a.CreatedAt >= weekStart)
            .CountAsync();

        var closedSprints = await db.Sprints
            .Where(s => boardIds.Contains(s.BoardId) && s.Status == Models.SprintStatus.Closed)
            .ToListAsync();

        var velocity = closedSprints.Count > 0
            ? closedSprints.Average(s => (double)s.TotalPoints)
            : 0.0;

        var activeToday = await db.BoardActivities
            .Where(a => boardIds.Contains(a.BoardId) && a.CreatedAt >= todayStart)
            .Select(a => a.UserId).Distinct().CountAsync();

        return new AnalyticsDashboardDto(completedThisWeek, velocity, activeToday, []);
    }
}

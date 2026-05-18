using CyberTask.API.Data;
using CyberTask.API.DTOs.Sprints;
using CyberTask.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.CQRS.Queries;

public class GetBurndownQuery(AppDbContext db)
{
    public async Task<List<BurndownPointDto>> ExecuteAsync(int sprintId)
    {
        var sprint = await db.Sprints.FindAsync(sprintId)
            ?? throw new KeyNotFoundException($"Sprint {sprintId} not found.");

        // Compute actual total from cards (avoids stale TotalPoints field)
        var totalPoints = await db.Cards
            .Where(c => c.SprintId == sprintId)
            .SumAsync(c => c.StoryPoints);

        if (totalPoints == 0) totalPoints = sprint.TotalPoints; // fallback if no cards

        var totalDays = (sprint.EndDate - sprint.StartDate).Days;
        var points = new List<BurndownPointDto>();

        var activities = await db.BoardActivities
            .Where(a => a.Type == ActivityType.CardMoved && a.CardId != null &&
                        a.CreatedAt >= sprint.StartDate)
            .OrderBy(a => a.CreatedAt)
            .ToListAsync();

        for (var i = 0; i <= totalDays; i++)
        {
            var day = sprint.StartDate.AddDays(i);
            var ideal = (int)Math.Round(totalPoints * (1 - (double)i / totalDays));

            int? actual = day <= DateTime.UtcNow.Date
                ? totalPoints - activities.Count(a => a.CreatedAt.Date <= day)
                : null;

            points.Add(new BurndownPointDto(day, ideal, actual));
        }

        return points;
    }
}

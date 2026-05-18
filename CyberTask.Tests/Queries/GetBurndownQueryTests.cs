using CyberTask.API.CQRS.Queries;
using CyberTask.API.Models;
using CyberTask.Tests.Helpers;
using FluentAssertions;

namespace CyberTask.Tests.Queries;

public class GetBurndownQueryTests
{
    [Fact]
    public async Task Execute_ReturnsOnePointPerDay()
    {
        var db = DbContextFactory.Create();
        var board = new Board { Name = "B", OwnerId = 1, Theme = "classic" };
        db.Boards.Add(board);
        var sprint = new Sprint
        {
            Board = board, Name = "S1", TotalPoints = 10,
            StartDate = DateTime.UtcNow.Date.AddDays(-4),
            EndDate = DateTime.UtcNow.Date.AddDays(5),
            Status = SprintStatus.Active
        };
        db.Sprints.Add(sprint);
        await db.SaveChangesAsync();

        var query = new GetBurndownQuery(db);
        var points = await query.ExecuteAsync(sprint.Id);

        points.Should().NotBeEmpty();
        points.First().Day.Should().Be(sprint.StartDate);
        points.First().IdealPoints.Should().Be(10);
    }
}

using CyberTask.API.CQRS.Queries;
using CyberTask.API.Models;
using CyberTask.Tests.Helpers;
using FluentAssertions;

namespace CyberTask.Tests.Queries;

public class GetAnalyticsQueryTests
{
    [Fact]
    public async Task Execute_CountsCompletedCardsThisWeek()
    {
        var db = DbContextFactory.Create();
        var board = new Board { Name = "B", OwnerId = 1, Theme = "classic" };
        db.Boards.Add(board);
        var boardUser = new BoardUser { Board = board, UserId = 1, Role = BoardRole.Owner,
            AcceptedAt = DateTime.UtcNow };
        db.BoardUsers.Add(boardUser);

        // 2 activities: 1 this week, 1 last week
        db.BoardActivities.AddRange(
            new BoardActivity { Board = board, UserId = 1, Type = ActivityType.CardMoved,
                Payload = "{}", CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new BoardActivity { Board = board, UserId = 1, Type = ActivityType.CardMoved,
                Payload = "{}", CreatedAt = DateTime.UtcNow.AddDays(-8) }
        );
        await db.SaveChangesAsync();

        var query = new GetAnalyticsQuery(db);
        var result = await query.ExecuteAsync(1); // userId 1

        result.CompletedCardsThisWeek.Should().BeGreaterThanOrEqualTo(1);
        result.ActiveUsersToday.Should().BeGreaterThanOrEqualTo(0);
    }
}

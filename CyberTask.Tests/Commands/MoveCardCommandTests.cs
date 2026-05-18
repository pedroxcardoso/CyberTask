using CyberTask.API.CQRS.Commands;
using CyberTask.API.Models;
using CyberTask.Tests.Helpers;
using FluentAssertions;

namespace CyberTask.Tests.Commands;

public class MoveCardCommandTests
{
    [Fact]
    public async Task Execute_UpdatesColumnAndOrder()
    {
        var db = DbContextFactory.Create();
        var board = new Board { Name = "B", OwnerId = 1, Theme = "classic" };
        db.Boards.Add(board);
        var col1 = new Column { Board = board, Name = "Todo", Order = 1 };
        var col2 = new Column { Board = board, Name = "Done", Order = 2 };
        db.Columns.AddRange(col1, col2);
        var card = new Card { Column = col1, Title = "T", Order = 1 };
        db.Cards.Add(card);
        await db.SaveChangesAsync();

        var cmd = new MoveCardCommand(db);
        var result = await cmd.ExecuteAsync(card.Id, col2.Id, 1, userId: 1);

        result.UndoToken.Should().NotBeNullOrEmpty();
        var updated = await db.Cards.FindAsync(card.Id);
        updated!.ColumnId.Should().Be(col2.Id);
        updated.Order.Should().Be(1);
    }

    [Fact]
    public async Task Execute_ThrowsWhenCardNotFound()
    {
        var db = DbContextFactory.Create();
        var cmd = new MoveCardCommand(db);

        var act = () => cmd.ExecuteAsync(999, 1, 1, userId: 1);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}

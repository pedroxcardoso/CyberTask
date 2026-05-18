using CyberTask.API.CQRS.Commands;
using CyberTask.API.Models;
using CyberTask.API.Services;
using CyberTask.Tests.Helpers;
using FluentAssertions;

namespace CyberTask.Tests.Services;

public class UndoServiceTests
{
    [Fact]
    public async Task UndoMove_ReturnsFalse_WhenNoActivity()
    {
        var db = DbContextFactory.Create();
        var svc = new UndoService(db);

        var result = await svc.UndoMoveAsync(999, "token", userId: 1);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task UndoMove_ReturnsFalse_WhenTokenMismatch()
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
        await cmd.ExecuteAsync(card.Id, col2.Id, 1, userId: 1);

        var svc = new UndoService(db);
        var result = await svc.UndoMoveAsync(card.Id, "wrong-token", userId: 1);

        result.Should().BeFalse();
    }
}

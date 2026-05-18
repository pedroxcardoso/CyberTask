using CyberTask.API.Data;
using CyberTask.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.CQRS.Commands;

public record MoveCardResult(string UndoToken, int FromColumnId, int ToColumnId);

public class MoveCardCommand(AppDbContext db)
{
    public async Task<MoveCardResult> ExecuteAsync(
        int cardId, int toColumnId, int newOrder, int userId)
    {
        var card = await db.Cards.FirstOrDefaultAsync(c => c.Id == cardId)
            ?? throw new KeyNotFoundException($"Card {cardId} not found.");

        var fromColumnId = card.ColumnId;
        var undoToken = Guid.NewGuid().ToString("N");

        // Log activity before moving
        db.BoardActivities.Add(new BoardActivity
        {
            BoardId = await db.Columns.Where(c => c.Id == toColumnId)
                               .Select(c => c.BoardId).FirstAsync(),
            UserId = userId,
            CardId = cardId,
            Type = ActivityType.CardMoved,
            Payload = System.Text.Json.JsonSerializer.Serialize(new
            {
                fromColumnId, toColumnId, newOrder, undoToken,
                undoExpiresAt = DateTime.UtcNow.AddSeconds(30)
            })
        });

        card.ColumnId = toColumnId;
        card.Order = newOrder;
        await db.SaveChangesAsync();

        return new MoveCardResult(undoToken, fromColumnId, toColumnId);
    }
}

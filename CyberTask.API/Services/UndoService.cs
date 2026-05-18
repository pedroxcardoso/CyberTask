using System.Text.Json;
using CyberTask.API.Data;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.Services;

public class UndoService(AppDbContext db)
{
    public async Task<bool> UndoMoveAsync(int cardId, string undoToken, int userId)
    {
        var activity = await db.BoardActivities
            .Where(a => a.CardId == cardId && a.UserId == userId &&
                        a.Type == Models.ActivityType.CardMoved)
            .OrderByDescending(a => a.CreatedAt)
            .FirstOrDefaultAsync();

        if (activity == null) return false;

        var payload = JsonDocument.Parse(activity.Payload).RootElement;
        if (payload.GetProperty("undoToken").GetString() != undoToken) return false;

        var expiresAt = payload.GetProperty("undoExpiresAt").GetDateTime();
        if (DateTime.UtcNow > expiresAt) return false;

        var fromColumnId = payload.GetProperty("fromColumnId").GetInt32();
        var card = await db.Cards.FirstOrDefaultAsync(c => c.Id == cardId);
        if (card == null) return false;

        card.ColumnId = fromColumnId;
        db.BoardActivities.Remove(activity);
        await db.SaveChangesAsync();
        return true;
    }
}

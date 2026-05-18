using CyberTask.API.Data;
using CyberTask.API.DTOs.Cards;
using CyberTask.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.CQRS.Commands;

public class CreateCardCommand(AppDbContext db)
{
    public async Task<Card> ExecuteAsync(int columnId, CreateCardRequest req, int userId)
    {
        var maxOrder = await db.Cards
            .Where(c => c.ColumnId == columnId)
            .Select(c => (int?)c.Order).MaxAsync() ?? 0;

        if (!Enum.TryParse<CardPriority>(req.Priority, out var priority))
            priority = CardPriority.Medium;

        var card = new Card
        {
            ColumnId = columnId, Title = req.Title, Description = req.Description,
            Priority = priority, StoryPoints = req.StoryPoints,
            DueDate = req.DueDate, AssigneeId = req.AssigneeId, Order = maxOrder + 1
        };
        db.Cards.Add(card);
        await db.SaveChangesAsync(); // get card.Id before logging activity

        var boardId = await db.Columns.Where(c => c.Id == columnId)
                               .Select(c => c.BoardId).FirstAsync();
        db.BoardActivities.Add(new BoardActivity
        {
            BoardId = boardId, UserId = userId, CardId = card.Id,
            Type = ActivityType.CardCreated,
            Payload = System.Text.Json.JsonSerializer.Serialize(new { title = req.Title })
        });
        await db.SaveChangesAsync();

        return card;
    }
}

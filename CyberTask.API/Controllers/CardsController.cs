using System.Security.Claims;
using CyberTask.API.CQRS.Commands;
using CyberTask.API.Data;
using CyberTask.API.DTOs.Cards;
using CyberTask.API.Hubs;
using CyberTask.API.Models;
using CyberTask.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.Controllers;

[ApiController]
[Authorize]
public class CardsController(AppDbContext db, UndoService undoSvc,
    CreateCardCommand createCmd, MoveCardCommand moveCmd,
    IHubContext<BoardHub> hub) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<bool> IsBoardMemberByCardAsync(int cardId)
    {
        var boardId = await db.Cards
            .Where(c => c.Id == cardId)
            .Select(c => c.Column.BoardId)
            .FirstOrDefaultAsync();
        return await db.BoardUsers.AnyAsync(bu =>
            bu.BoardId == boardId && bu.UserId == CurrentUserId && bu.AcceptedAt != null);
    }

    private async Task<bool> IsBoardMemberByColumnAsync(int columnId) =>
        await db.Columns
            .Where(c => c.Id == columnId)
            .AnyAsync(c => db.BoardUsers.Any(bu =>
                bu.BoardId == c.BoardId && bu.UserId == CurrentUserId && bu.AcceptedAt != null));

    [HttpGet("api/columns/{columnId}/cards")]
    public async Task<IActionResult> List(int columnId)
    {
        if (!await IsBoardMemberByColumnAsync(columnId)) return Forbid();
        var cards = await db.Cards
            .Where(c => c.ColumnId == columnId)
            .OrderBy(c => c.Order)
            .Include(c => c.Assignee)
            .Select(c => new CardDto(c.Id, c.ColumnId, c.SprintId, c.AssigneeId, c.Title,
                c.Description, c.Priority.ToString(), c.StoryPoints, c.Order, c.DueDate, c.CreatedAt,
                c.Assignee != null ? c.Assignee.Name : null))
            .ToListAsync();
        return Ok(cards);
    }

    [HttpGet("api/cards/{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var c = await db.Cards.Include(c => c.Assignee).FirstOrDefaultAsync(c => c.Id == id);
        if (c == null) return NotFound();
        if (!await IsBoardMemberByCardAsync(id)) return Forbid();
        return Ok(new CardDto(c.Id, c.ColumnId, c.SprintId, c.AssigneeId, c.Title,
            c.Description, c.Priority.ToString(), c.StoryPoints, c.Order, c.DueDate, c.CreatedAt,
            c.Assignee?.Name));
    }

    [HttpPost("api/columns/{columnId}/cards")]
    public async Task<IActionResult> Create(int columnId, CreateCardRequest req)
    {
        if (!await IsBoardMemberByColumnAsync(columnId)) return Forbid();
        var card = await createCmd.ExecuteAsync(columnId, req, CurrentUserId);
        var boardId = await db.Columns.Where(c => c.Id == columnId).Select(c => c.BoardId).FirstOrDefaultAsync();
        await hub.Clients.Group($"board-{boardId}").SendAsync("CardCreated",
            new { card.Id, card.ColumnId, card.Title, card.Order });
        return CreatedAtAction(nameof(Get), new { id = card.Id }, card);
    }

    [HttpPut("api/cards/{id}")]
    public async Task<IActionResult> Update(int id, UpdateCardRequest req)
    {
        var card = await db.Cards.FirstOrDefaultAsync(c => c.Id == id);
        if (card == null) return NotFound();
        if (!await IsBoardMemberByCardAsync(id)) return Forbid();
        if (!Enum.TryParse<CardPriority>(req.Priority, out var priority)) priority = CardPriority.Medium;
        card.Title = req.Title; card.Description = req.Description;
        card.Priority = priority; card.StoryPoints = req.StoryPoints;
        card.DueDate = req.DueDate; card.AssigneeId = req.AssigneeId; card.SprintId = req.SprintId;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("api/cards/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var card = await db.Cards.FirstOrDefaultAsync(c => c.Id == id);
        if (card == null) return NotFound();
        if (!await IsBoardMemberByCardAsync(id)) return Forbid();
        card.DeletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPatch("api/cards/{id}/move")]
    public async Task<IActionResult> Move(int id, MoveCardRequest req)
    {
        if (!await IsBoardMemberByCardAsync(id)) return Forbid();
        var sourceBoardId = await db.Cards
            .Where(c => c.Id == id)
            .Select(c => c.Column.BoardId)
            .FirstOrDefaultAsync();
        var destBoardId = await db.Columns
            .Where(c => c.Id == req.ToColumnId)
            .Select(c => (int?)c.BoardId)
            .FirstOrDefaultAsync();
        if (destBoardId == null || destBoardId != sourceBoardId)
            return BadRequest(new { message = "Target column does not belong to this board." });
        try
        {
            var result = await moveCmd.ExecuteAsync(id, req.ToColumnId, req.NewOrder, CurrentUserId);
            var boardId = await db.Columns.Where(c => c.Id == req.ToColumnId).Select(c => c.BoardId).FirstAsync();
            await hub.Clients.Group($"board-{boardId}").SendAsync("CardMoved", new
            {
                cardId = id, result.FromColumnId, result.ToColumnId, req.NewOrder, result.UndoToken
            });
            return Ok(new { result.UndoToken });
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpPost("api/cards/{id}/undo/{token}")]
    public async Task<IActionResult> UndoMove(int id, string token)
    {
        if (!await IsBoardMemberByCardAsync(id)) return Forbid();
        var success = await undoSvc.UndoMoveAsync(id, token, CurrentUserId);
        return success ? Ok() : BadRequest(new { message = "Undo expired or invalid." });
    }
}

using System.Security.Claims;
using CyberTask.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.Controllers;

[ApiController]
[Route("api/boards/{boardId}/activities")]
[Authorize]
public class BoardActivitiesController(AppDbContext db) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<bool> IsMemberAsync(int boardId) =>
        await db.BoardUsers.AnyAsync(bu =>
            bu.BoardId == boardId && bu.UserId == CurrentUserId && bu.AcceptedAt != null);

    [HttpGet]
    public async Task<IActionResult> List(int boardId, [FromQuery] int take = 20)
    {
        if (!await IsMemberAsync(boardId)) return Forbid();
        take = Math.Clamp(take, 1, 100);
        var activities = await db.BoardActivities
            .Where(a => a.BoardId == boardId)
            .OrderByDescending(a => a.CreatedAt)
            .Take(take)
            .Include(a => a.User)
            .Include(a => a.Card)
            .Select(a => new
            {
                a.Id, a.Type, a.Payload, a.CreatedAt, a.CardId,
                CardTitle = a.Card != null ? a.Card.Title : null,
                User = new { a.User.Id, a.User.Name, a.User.AvatarUrl }
            })
            .ToListAsync();
        return Ok(activities);
    }
}

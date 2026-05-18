using System.Security.Claims;
using CyberTask.API.Data;
using CyberTask.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.Controllers;

[ApiController]
[Authorize]
public class CommentsController(AppDbContext db) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<bool> IsBoardMemberByCardAsync(int cardId) =>
        await db.Cards
            .Where(c => c.Id == cardId)
            .AnyAsync(c => db.BoardUsers.Any(bu =>
                bu.BoardId == c.Column.BoardId &&
                bu.UserId == CurrentUserId &&
                bu.AcceptedAt != null));

    [HttpGet("api/cards/{cardId}/comments")]
    public async Task<IActionResult> List(int cardId)
    {
        if (!await IsBoardMemberByCardAsync(cardId)) return Forbid();
        var comments = await db.Comments
            .Where(c => c.CardId == cardId)
            .Include(c => c.Author)
            .OrderBy(c => c.CreatedAt)
            .Select(c => new { c.Id, c.CardId, c.Content, c.CreatedAt, c.EditedAt,
                Author = new { c.Author.Id, c.Author.Name, c.Author.AvatarUrl } })
            .ToListAsync();
        return Ok(comments);
    }

    [HttpPost("api/cards/{cardId}/comments")]
    public async Task<IActionResult> Create(int cardId, [FromBody] string content)
    {
        if (!await IsBoardMemberByCardAsync(cardId)) return Forbid();
        var comment = new Comment { CardId = cardId, AuthorId = CurrentUserId, Content = content };
        db.Comments.Add(comment);
        await db.SaveChangesAsync();
        return CreatedAtAction(null, new { comment.Id, comment.Content, comment.CreatedAt });
    }

    [HttpPut("api/comments/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] string content)
    {
        var comment = await db.Comments.FirstOrDefaultAsync(c => c.Id == id);
        if (comment == null || comment.AuthorId != CurrentUserId) return Forbid();
        comment.Content = content; comment.EditedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("api/comments/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var comment = await db.Comments.FirstOrDefaultAsync(c => c.Id == id);
        if (comment == null || comment.AuthorId != CurrentUserId) return Forbid();
        comment.DeletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }
}

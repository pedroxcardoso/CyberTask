using System.Security.Claims;
using CyberTask.API.Data;
using CyberTask.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.Controllers;

[ApiController]
[Authorize]
public class AttachmentsController(AppDbContext db, FileService fileSvc, IWebHostEnvironment env) : ControllerBase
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

    [HttpGet("api/cards/{cardId}/attachments")]
    public async Task<IActionResult> List(int cardId)
    {
        if (!await IsBoardMemberByCardAsync(cardId)) return Forbid();
        var attachments = await db.Attachments
            .Where(a => a.CardId == cardId)
            .Include(a => a.UploadedBy)
            .Select(a => new { a.Id, a.FileName, a.FileSize, a.MimeType, a.CreatedAt,
                UploadedBy = new { a.UploadedBy.Id, a.UploadedBy.Name } })
            .ToListAsync();
        return Ok(attachments);
    }

    [HttpPost("api/cards/{cardId}/attachments")]
    public async Task<IActionResult> Upload(int cardId, IFormFile file)
    {
        if (!await IsBoardMemberByCardAsync(cardId)) return Forbid();
        try
        {
            var attachment = await fileSvc.SaveAsync(cardId, file, CurrentUserId);
            return Ok(new { attachment.Id, attachment.FileName, attachment.FileSize, attachment.MimeType });
        }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("api/attachments/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var attachment = await db.Attachments.FindAsync(id);
        if (attachment == null) return NotFound();
        if (!await IsBoardMemberByCardAsync(attachment.CardId)) return Forbid();
        if (attachment.UploadedById != CurrentUserId) return Forbid();
        var fullPath = Path.Combine(env.WebRootPath, attachment.FilePath);
        if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
        db.Attachments.Remove(attachment);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

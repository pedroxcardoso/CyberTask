using System.Security.Claims;
using CyberTask.API.Data;
using CyberTask.API.DTOs.Boards;
using CyberTask.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.Controllers;

[ApiController]
[Route("api/boards/{boardId}/members")]
[Authorize]
public class BoardMembersController(AppDbContext db) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<bool> IsMemberAsync(int boardId) =>
        await db.BoardUsers.AnyAsync(bu =>
            bu.BoardId == boardId && bu.UserId == CurrentUserId && bu.AcceptedAt != null);

    [HttpGet]
    public async Task<IActionResult> List(int boardId)
    {
        if (!await IsMemberAsync(boardId)) return Forbid();
        var members = await db.BoardUsers
            .Where(bu => bu.BoardId == boardId && bu.AcceptedAt != null)
            .Include(bu => bu.User)
            .Select(bu => new BoardMemberDto(bu.UserId, bu.User.Name, bu.User.Email,
                bu.User.AvatarUrl, bu.Role.ToString()))
            .ToListAsync();
        return Ok(members);
    }

    [HttpPost("invite")]
    public async Task<IActionResult> Invite(int boardId, InviteMemberRequest req)
    {
        if (!await IsMemberAsync(boardId)) return Forbid();
        var targetUser = await db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
        if (targetUser == null) return NotFound(new { message = "User not found." });

        var alreadyMember = await db.BoardUsers.AnyAsync(bu =>
            bu.BoardId == boardId && bu.UserId == targetUser.Id);
        if (alreadyMember) return Conflict(new { message = "User is already a member." });

        var role = Enum.TryParse<BoardRole>(req.Role, out var r) ? r : BoardRole.Member;
        var token = Guid.NewGuid().ToString("N");
        db.BoardUsers.Add(new BoardUser { BoardId = boardId, UserId = targetUser.Id,
            Role = role, InviteToken = token });
        await db.SaveChangesAsync();

        return Ok(new { inviteToken = token });
    }

    [HttpGet("/api/boards/join/{token}")]
    public async Task<IActionResult> AcceptInvite(string token)
    {
        var invite = await db.BoardUsers.FirstOrDefaultAsync(bu => bu.InviteToken == token);
        if (invite == null) return NotFound();
        if (invite.UserId != CurrentUserId) return Forbid();

        var boardExists = await db.Boards.AnyAsync(b => b.Id == invite.BoardId);
        if (!boardExists) return NotFound(new { message = "Board no longer exists." });

        invite.AcceptedAt = DateTime.UtcNow;
        invite.InviteToken = null;
        await db.SaveChangesAsync();
        return Ok(new { boardId = invite.BoardId });
    }
}

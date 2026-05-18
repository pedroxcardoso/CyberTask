using System.Security.Claims;
using CyberTask.API.CQRS.Queries;
using CyberTask.API.Data;
using CyberTask.API.DTOs.Boards;
using CyberTask.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.Controllers;

[ApiController]
[Route("api/boards")]
[Authorize]
public class BoardsController(AppDbContext db, GetBoardQuery boardQuery) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var boards = await db.BoardUsers
            .Where(bu => bu.UserId == CurrentUserId && bu.AcceptedAt != null)
            .Include(bu => bu.Board).ThenInclude(b => b.Members)
            .Select(bu => new { bu.Board.Id, bu.Board.Name, bu.Board.Theme, bu.Board.CreatedAt,
                MemberCount = bu.Board.Members.Count(m => m.AcceptedAt != null) })
            .ToListAsync();
        return Ok(boards);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBoardRequest req)
    {
        var board = new Board { Name = req.Name, Description = req.Description,
            Theme = req.Theme, OwnerId = CurrentUserId };
        db.Boards.Add(board);
        await db.SaveChangesAsync();

        // Owner is automatically a member
        db.BoardUsers.Add(new BoardUser { BoardId = board.Id, UserId = CurrentUserId,
            Role = BoardRole.Owner, AcceptedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = board.Id }, new { board.Id, board.Name, board.Theme });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var board = await boardQuery.ExecuteAsync(id, CurrentUserId);
        return board == null ? NotFound() : Ok(board);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateBoardRequest req)
    {
        var board = await db.Boards.FirstOrDefaultAsync(b => b.Id == id);
        if (board == null) return NotFound();
        if (!await IsMemberAsync(id)) return Forbid();

        board.Name = req.Name;
        board.Description = req.Description;
        board.Theme = req.Theme;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var board = await db.Boards.FirstOrDefaultAsync(b => b.Id == id);
        if (board == null) return NotFound();
        if (board.OwnerId != CurrentUserId) return Forbid();

        board.DeletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<bool> IsMemberAsync(int boardId) =>
        await db.BoardUsers.AnyAsync(bu =>
            bu.BoardId == boardId && bu.UserId == CurrentUserId && bu.AcceptedAt != null);
}

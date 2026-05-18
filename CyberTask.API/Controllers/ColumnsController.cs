using System.Security.Claims;
using CyberTask.API.Data;
using CyberTask.API.DTOs.Boards;
using CyberTask.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.Controllers;

[ApiController]
[Authorize]
public class ColumnsController(AppDbContext db) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private async Task<bool> IsMemberAsync(int boardId) =>
        await db.BoardUsers.AnyAsync(bu =>
            bu.BoardId == boardId && bu.UserId == CurrentUserId && bu.AcceptedAt != null);

    [HttpGet("api/boards/{boardId}/columns")]
    public async Task<IActionResult> List(int boardId)
    {
        if (!await IsMemberAsync(boardId)) return Forbid();
        var cols = await db.Columns
            .Where(c => c.BoardId == boardId)
            .OrderBy(c => c.Order)
            .Select(c => new ColumnDto(c.Id, c.Name, c.Order, c.Color, c.WipLimit))
            .ToListAsync();
        return Ok(cols);
    }

    [HttpPost("api/boards/{boardId}/columns")]
    public async Task<IActionResult> Create(int boardId, CreateColumnRequest req)
    {
        if (!await IsMemberAsync(boardId)) return Forbid();
        var maxOrder = await db.Columns.Where(c => c.BoardId == boardId)
            .Select(c => (int?)c.Order).MaxAsync() ?? 0;
        var col = new Column { BoardId = boardId, Name = req.Name,
            Color = req.Color, WipLimit = req.WipLimit, Order = maxOrder + 1 };
        db.Columns.Add(col);
        await db.SaveChangesAsync();
        return CreatedAtAction(null, new ColumnDto(col.Id, col.Name, col.Order, col.Color, col.WipLimit));
    }

    [HttpPut("api/columns/{id}")]
    public async Task<IActionResult> Update(int id, CreateColumnRequest req)
    {
        var col = await db.Columns.FindAsync(id);
        if (col == null) return NotFound();
        if (!await IsMemberAsync(col.BoardId)) return Forbid();
        col.Name = req.Name; col.Color = req.Color; col.WipLimit = req.WipLimit;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("api/columns/{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var col = await db.Columns.FindAsync(id);
        if (col == null) return NotFound();
        if (!await IsMemberAsync(col.BoardId)) return Forbid();
        db.Columns.Remove(col);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

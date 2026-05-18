using System.Security.Claims;
using CyberTask.API.CQRS.Queries;
using CyberTask.API.Data;
using CyberTask.API.DTOs.Sprints;
using CyberTask.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.Controllers;

[ApiController]
[Authorize]
public class SprintsController(AppDbContext db, GetBurndownQuery burndownQuery) : ControllerBase
{
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("api/boards/{boardId}/sprints")]
    public async Task<IActionResult> List(int boardId)
    {
        if (!await IsMemberAsync(boardId)) return Forbid();
        var sprints = await db.Sprints
            .Where(s => s.BoardId == boardId)
            .OrderByDescending(s => s.StartDate)
            .Select(s => new SprintDto(s.Id, s.Name, s.Goal, s.StartDate, s.EndDate,
                s.Status.ToString(), s.TotalPoints, s.BoardId))
            .ToListAsync();
        return Ok(sprints);
    }

    [HttpPost("api/boards/{boardId}/sprints")]
    public async Task<IActionResult> Create(int boardId, CreateSprintRequest req)
    {
        if (!await IsMemberAsync(boardId)) return Forbid();
        var sprint = new Sprint { BoardId = boardId, Name = req.Name, Goal = req.Goal,
            StartDate = req.StartDate, EndDate = req.EndDate };
        db.Sprints.Add(sprint);
        await db.SaveChangesAsync();
        return CreatedAtAction(null, new SprintDto(sprint.Id, sprint.Name, sprint.Goal,
            sprint.StartDate, sprint.EndDate, sprint.Status.ToString(), sprint.TotalPoints, boardId));
    }

    [HttpPut("api/sprints/{id}")]
    public async Task<IActionResult> Update(int id, CreateSprintRequest req)
    {
        var sprint = await db.Sprints.FindAsync(id);
        if (sprint == null) return NotFound();
        if (!await IsMemberAsync(sprint.BoardId)) return Forbid();
        sprint.Name = req.Name; sprint.Goal = req.Goal;
        sprint.StartDate = req.StartDate; sprint.EndDate = req.EndDate;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("api/sprints/{id}/burndown")]
    public async Task<IActionResult> Burndown(int id)
    {
        var sprint = await db.Sprints.FindAsync(id);
        if (sprint == null) return NotFound();
        if (!await IsMemberAsync(sprint.BoardId)) return Forbid();
        try { return Ok(await burndownQuery.ExecuteAsync(id)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    private async Task<bool> IsMemberAsync(int boardId) =>
        await db.BoardUsers.AnyAsync(bu =>
            bu.BoardId == boardId && bu.UserId == CurrentUserId && bu.AcceptedAt != null);
}

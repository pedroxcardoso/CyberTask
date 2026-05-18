using CyberTask.API.Data;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.CQRS.Queries;

public record SearchResultDto(string Type, int Id, string Label, string? Subtitle);

public class SearchQuery(AppDbContext db)
{
    public async Task<List<SearchResultDto>> ExecuteAsync(string q, int userId)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Length < 2) return [];

        var boardIds = await db.BoardUsers
            .Where(bu => bu.UserId == userId && bu.AcceptedAt != null)
            .Select(bu => bu.BoardId).ToListAsync();

        var cards = await db.Cards
            .Where(c => boardIds.Contains(c.Column.BoardId) && c.Title.Contains(q))
            .Select(c => new SearchResultDto("card", c.Id, c.Title, c.Column.Name))
            .Distinct()
            .Take(5)
            .ToListAsync();

        var boards = await db.Boards
            .Where(b => boardIds.Contains(b.Id) && b.Name.Contains(q))
            .Select(b => new SearchResultDto("board", b.Id, b.Name, null))
            .Distinct()
            .Take(3)
            .ToListAsync();

        var members = await db.BoardUsers
            .Where(bu => boardIds.Contains(bu.BoardId) && bu.AcceptedAt != null
                         && (bu.User.Name.Contains(q) || bu.User.Email.Contains(q)))
            .Select(bu => new SearchResultDto("member", bu.UserId, bu.User.Name, bu.User.Email))
            .Distinct()
            .Take(3)
            .ToListAsync();

        return [..cards, ..boards, ..members];
    }
}

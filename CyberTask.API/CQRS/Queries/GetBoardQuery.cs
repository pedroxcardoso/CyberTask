using CyberTask.API.Data;
using CyberTask.API.DTOs.Boards;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.CQRS.Queries;

public class GetBoardQuery(AppDbContext db)
{
    public async Task<BoardDto?> ExecuteAsync(int boardId, int requestingUserId)
    {
        var board = await db.Boards
            .Include(b => b.Members).ThenInclude(m => m.User)
            .Include(b => b.Columns)
            .FirstOrDefaultAsync(b => b.Id == boardId);

        if (board == null) return null;

        var isMember = board.Members.Any(m => m.UserId == requestingUserId && m.AcceptedAt != null);
        if (!isMember) return null;

        return new BoardDto(
            board.Id, board.Name, board.Description, board.Theme, board.OwnerId, board.CreatedAt,
            board.Members.Where(m => m.AcceptedAt != null).Select(m =>
                new BoardMemberDto(m.UserId, m.User.Name, m.User.Email, m.User.AvatarUrl, m.Role.ToString())
            ).ToList());
    }
}

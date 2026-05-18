namespace CyberTask.API.Services;

public class PresenceService
{
    private readonly Dictionary<int, HashSet<(string ConnectionId, int UserId, string UserName)>> _boards = new();

    public void JoinBoard(int boardId, string connectionId, int userId, string userName)
    {
        if (!_boards.TryGetValue(boardId, out var set))
        {
            set = new HashSet<(string, int, string)>();
            _boards[boardId] = set;
        }
        set.Add((connectionId, userId, userName));
    }

    public List<(int UserId, string UserName)> LeaveBoard(int boardId, string connectionId)
    {
        if (!_boards.TryGetValue(boardId, out var set)) return [];
        set.RemoveWhere(x => x.ConnectionId == connectionId);
        return set.Select(x => (x.UserId, x.UserName)).ToList();
    }

    public List<(int UserId, string UserName)> GetOnlineUsers(int boardId)
    {
        if (!_boards.TryGetValue(boardId, out var set)) return [];
        return set.Select(x => (x.UserId, x.UserName)).ToList();
    }

    public int? GetBoardByConnection(string connectionId)
    {
        foreach (var (boardId, set) in _boards)
            if (set.Any(x => x.ConnectionId == connectionId)) return boardId;
        return null;
    }
}

using System.Security.Claims;
using CyberTask.API.Data;
using CyberTask.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace CyberTask.API.Hubs;

[Authorize]
public class BoardHub(PresenceService presence, IServiceScopeFactory scopeFactory) : Hub
{
    private int CurrentUserId =>
        int.Parse(Context.User!.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string CurrentUserName =>
        Context.User!.FindFirstValue(ClaimTypes.Name) ?? "Unknown";

    public async Task JoinBoard(int boardId)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var isMember = await db.BoardUsers.AnyAsync(bu =>
            bu.BoardId == boardId && bu.UserId == CurrentUserId && bu.AcceptedAt != null);
        if (!isMember)
        {
            await Clients.Caller.SendAsync("Error", "Not a member of this board.");
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, $"board-{boardId}");
        presence.JoinBoard(boardId, Context.ConnectionId, CurrentUserId, CurrentUserName);
        var onlineUsers = presence.GetOnlineUsers(boardId);
        await Clients.Group($"board-{boardId}").SendAsync("UserJoined", new
        {
            userId = CurrentUserId, userName = CurrentUserName, onlineUsers
        });
    }

    public async Task LeaveBoard(int boardId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"board-{boardId}");
        var remaining = presence.LeaveBoard(boardId, Context.ConnectionId);
        await Clients.Group($"board-{boardId}").SendAsync("UserLeft", new
        {
            userId = CurrentUserId, onlineUsers = remaining
        });
    }

    public async Task StartTyping(int cardId)
    {
        var boardId = GetBoardFromContext();
        if (boardId == null) return;
        await Clients.OthersInGroup($"board-{boardId}").SendAsync("UserTyping", new
        {
            cardId, userId = CurrentUserId, userName = CurrentUserName, isTyping = true
        });
    }

    public async Task StopTyping(int cardId)
    {
        var boardId = GetBoardFromContext();
        if (boardId == null) return;
        await Clients.OthersInGroup($"board-{boardId}").SendAsync("UserTyping", new
        {
            cardId, userId = CurrentUserId, userName = CurrentUserName, isTyping = false
        });
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var boardId = presence.GetBoardByConnection(Context.ConnectionId);
        if (boardId.HasValue)
        {
            var remaining = presence.LeaveBoard(boardId.Value, Context.ConnectionId);
            await Clients.Group($"board-{boardId}").SendAsync("UserLeft", new
            {
                userId = CurrentUserId, onlineUsers = remaining
            });
        }
        await base.OnDisconnectedAsync(exception);
    }

    private int? GetBoardFromContext() =>
        presence.GetBoardByConnection(Context.ConnectionId);
}

namespace CyberTask.API.DTOs.Boards;

public record CreateBoardRequest(string Name, string? Description, string Theme = "classic");
public record UpdateBoardRequest(string Name, string? Description, string Theme);
public record InviteMemberRequest(string Email, string Role = "Member");

public record BoardMemberDto(int UserId, string Name, string Email, string? AvatarUrl, string Role);
public record BoardDto(int Id, string Name, string? Description, string Theme,
    int OwnerId, DateTime CreatedAt, List<BoardMemberDto> Members);

public record CreateColumnRequest(string Name, string? Color, int? WipLimit);
public record ColumnDto(int Id, string Name, int Order, string? Color, int? WipLimit);

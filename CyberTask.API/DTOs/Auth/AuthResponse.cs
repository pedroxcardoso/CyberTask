namespace CyberTask.API.DTOs.Auth;
public record UserDto(int Id, string Name, string Email, string? AvatarUrl);
public record AuthResponse(string AccessToken, string RefreshToken, UserDto User);

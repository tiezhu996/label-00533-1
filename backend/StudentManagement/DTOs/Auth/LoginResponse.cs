namespace StudentManagement.DTOs.Auth;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public long UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Nickname { get; set; }
    public string? Avatar { get; set; }
    public sbyte Role { get; set; }
    public DateTime ExpireTime { get; set; }
}

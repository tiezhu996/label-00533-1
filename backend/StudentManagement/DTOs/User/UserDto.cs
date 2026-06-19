namespace StudentManagement.DTOs.User;

public class UserDto
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Nickname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Avatar { get; set; }
    public sbyte Role { get; set; }
    public string RoleText => Role == 1 ? "管理员" : "普通用户";
    public sbyte Status { get; set; }
    public string StatusText => Status switch
    {
        1 => "启用",
        2 => "待审核",
        _ => "禁用"
    };
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

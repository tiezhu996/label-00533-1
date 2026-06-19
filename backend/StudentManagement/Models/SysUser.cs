namespace StudentManagement.Models;

/// <summary>
/// 系统用户实体
/// </summary>
[Serializable]
public class SysUser
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Nickname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Avatar { get; set; }
    public sbyte Role { get; set; } = 0; // 0-普通用户 1-管理员
    public sbyte Status { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

namespace StudentManagement.Models;

/// <summary>
/// 学生实体
/// </summary>
[Serializable]
public class Student
{
    public long Id { get; set; }
    public string StudentNo { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public sbyte Gender { get; set; } = 0;
    public DateOnly? BirthDate { get; set; }
    public string? Address { get; set; }
    public string? Remark { get; set; }
    public sbyte Status { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

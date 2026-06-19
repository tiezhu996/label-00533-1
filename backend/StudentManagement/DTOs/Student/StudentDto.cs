namespace StudentManagement.DTOs.Student;

public class StudentDto
{
    public long Id { get; set; }
    public string StudentNo { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public sbyte Gender { get; set; }
    public string GenderText => Gender switch
    {
        1 => "男",
        2 => "女",
        _ => "未知"
    };
    public DateOnly? BirthDate { get; set; }
    public string? Address { get; set; }
    public string? Remark { get; set; }
    public sbyte Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace StudentManagement.DTOs.Student;

public class UpdateStudentRequest
{
    [Required(ErrorMessage = "学号不能为空")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "学号长度必须在1-50个字符之间")]
    [RegularExpression(@"^\d+$", ErrorMessage = "学号只能是数字")]
    public string StudentNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "姓名不能为空")]
    [StringLength(50, MinimumLength = 1, ErrorMessage = "姓名长度必须在1-50个字符之间")]
    public string Name { get; set; } = string.Empty;

    [Phone(ErrorMessage = "手机号格式不正确")]
    [StringLength(20, ErrorMessage = "手机号长度不能超过20个字符")]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "邮箱格式不正确")]
    [StringLength(100, ErrorMessage = "邮箱长度不能超过100个字符")]
    public string? Email { get; set; }

    [Range(0, 2, ErrorMessage = "性别值必须是0、1或2")]
    public sbyte Gender { get; set; } = 0;

    public DateOnly? BirthDate { get; set; }

    [StringLength(255, ErrorMessage = "地址长度不能超过255个字符")]
    public string? Address { get; set; }

    [StringLength(1000, ErrorMessage = "备注长度不能超过1000个字符")]
    public string? Remark { get; set; }
}

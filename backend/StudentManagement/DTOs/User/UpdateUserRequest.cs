using System.ComponentModel.DataAnnotations;

namespace StudentManagement.DTOs.User;

public class UpdateUserRequest
{
    [StringLength(50, ErrorMessage = "昵称长度不能超过50个字符")]
    public string? Nickname { get; set; }

    [EmailAddress(ErrorMessage = "邮箱格式不正确")]
    [StringLength(100, ErrorMessage = "邮箱长度不能超过100个字符")]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "手机号格式不正确")]
    [StringLength(20, ErrorMessage = "手机号长度不能超过20个字符")]
    public string? Phone { get; set; }

    [Range(0, 1, ErrorMessage = "状态值必须是0或1")]
    public sbyte? Status { get; set; }

    [Range(0, 1, ErrorMessage = "角色值必须是0或1")]
    public sbyte? Role { get; set; }
}

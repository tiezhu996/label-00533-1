using System.ComponentModel.DataAnnotations;

namespace StudentManagement.DTOs.Auth;

public class LoginRequest
{
    [Required(ErrorMessage = "用户名不能为空")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "用户名长度必须在2-50个字符之间")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "密码不能为空")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "密码长度必须在6-100个字符之间")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "验证码不能为空")]
    [StringLength(10, MinimumLength = 4, ErrorMessage = "验证码格式不正确")]
    public string CaptchaCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "验证码Key不能为空")]
    public string CaptchaKey { get; set; } = string.Empty;
}

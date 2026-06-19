namespace StudentManagement.DTOs.Auth;

public class CaptchaResponse
{
    public string Key { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
}

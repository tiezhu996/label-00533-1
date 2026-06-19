namespace StudentManagement.DTOs.User;

public class UserQueryRequest
{
    public string? Keyword { get; set; }
    public string? Username { get; set; }
    public sbyte? Status { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

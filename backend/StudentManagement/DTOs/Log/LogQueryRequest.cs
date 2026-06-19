namespace StudentManagement.DTOs.Log;

public class LogQueryRequest
{
    public string? Username { get; set; }
    public string? Module { get; set; }
    public string? Action { get; set; }
    public sbyte? Status { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

namespace StudentManagement.DTOs.Log;

public class OperationLogDto
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string? Username { get; set; }
    public string? Module { get; set; }
    public string? Action { get; set; }
    public string? Description { get; set; }
    public string? RequestUrl { get; set; }
    public string? RequestMethod { get; set; }
    public string? IpAddress { get; set; }
    public int? ExecutionTime { get; set; }
    public sbyte Status { get; set; }
    public string StatusText => Status == 1 ? "成功" : "失败";
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; }
}

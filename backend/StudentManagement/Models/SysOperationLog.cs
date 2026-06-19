namespace StudentManagement.Models;

/// <summary>
/// 操作日志实体
/// </summary>
[Serializable]
public class SysOperationLog
{
    public long Id { get; set; }
    public long? UserId { get; set; }
    public string? Username { get; set; }
    public string? Module { get; set; }
    public string? Action { get; set; }
    public long? TargetId { get; set; }
    public string? TargetType { get; set; }
    public string? Description { get; set; }
    public string? RequestUrl { get; set; }
    public string? RequestMethod { get; set; }
    public string? RequestParams { get; set; }
    public string? ResponseData { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public int? ExecutionTime { get; set; }
    public sbyte Status { get; set; } = 1;
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

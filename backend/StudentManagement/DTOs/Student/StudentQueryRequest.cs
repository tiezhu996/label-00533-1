namespace StudentManagement.DTOs.Student;

public class StudentQueryRequest
{
    public string? Keyword { get; set; }
    public string? StudentNo { get; set; }
    public string? Name { get; set; }
    public sbyte? Gender { get; set; }
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

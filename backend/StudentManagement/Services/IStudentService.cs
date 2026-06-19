using StudentManagement.DTOs.Common;
using StudentManagement.DTOs.Student;

namespace StudentManagement.Services;

public interface IStudentService
{
    Task<PagedResult<StudentDto>> GetListAsync(StudentQueryRequest request);
    Task<StudentDto?> GetByIdAsync(long id);
    Task<StudentDto> CreateAsync(CreateStudentRequest request);
    Task<StudentDto> UpdateAsync(long id, UpdateStudentRequest request);
    Task DeleteAsync(long id);
}

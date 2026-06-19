using StudentManagement.Data;
using StudentManagement.DTOs.Common;
using StudentManagement.DTOs.Student;
using StudentManagement.Exceptions;
using StudentManagement.Models;

namespace StudentManagement.Services;

public class StudentService : IStudentService
{
    private readonly BinaryDataStore _dataStore;

    public StudentService(BinaryDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public Task<PagedResult<StudentDto>> GetListAsync(StudentQueryRequest request)
    {
        var allStudents = _dataStore.GetAllStudents().Where(s => s.Status == 1);

        // 关键字搜索
        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var keyword = request.Keyword.Trim().ToLower();
            allStudents = allStudents.Where(s =>
                s.Name.ToLower().Contains(keyword) ||
                s.StudentNo.ToLower().Contains(keyword) ||
                (s.Phone != null && s.Phone.Contains(keyword)));
        }

        // 学号筛选
        if (!string.IsNullOrWhiteSpace(request.StudentNo))
        {
            allStudents = allStudents.Where(s => s.StudentNo.Contains(request.StudentNo));
        }

        // 姓名筛选
        if (!string.IsNullOrWhiteSpace(request.Name))
        {
            allStudents = allStudents.Where(s => s.Name.Contains(request.Name));
        }

        // 性别筛选
        if (request.Gender.HasValue)
        {
            allStudents = allStudents.Where(s => s.Gender == request.Gender.Value);
        }

        var total = allStudents.Count();

        var items = allStudents
            .OrderByDescending(s => s.CreatedAt)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(s => MapToDto(s))
            .ToList();

        return Task.FromResult(new PagedResult<StudentDto>
        {
            Items = items,
            Total = total,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        });
    }

    public Task<StudentDto?> GetByIdAsync(long id)
    {
        var student = _dataStore.GetStudentById(id);
        if (student == null || student.Status != 1) return Task.FromResult<StudentDto?>(null);
        return Task.FromResult<StudentDto?>(MapToDto(student));
    }

    public Task<StudentDto> CreateAsync(CreateStudentRequest request)
    {
        // 检查学号是否已存在
        var existingStudent = _dataStore.GetStudentByStudentNo(request.StudentNo);
        if (existingStudent != null && existingStudent.Status == 1)
        {
            throw new BusinessException("学号已存在");
        }

        var student = new Student
        {
            StudentNo = request.StudentNo,
            Name = request.Name,
            Phone = request.Phone,
            Email = request.Email,
            Gender = request.Gender,
            BirthDate = request.BirthDate,
            Address = request.Address,
            Remark = request.Remark,
            Status = 1
        };

        var created = _dataStore.AddStudent(student);
        return Task.FromResult(MapToDto(created));
    }

    public Task<StudentDto> UpdateAsync(long id, UpdateStudentRequest request)
    {
        var student = _dataStore.GetStudentById(id);
        if (student == null || student.Status != 1)
        {
            throw new NotFoundException("学生不存在");
        }

        // 检查学号是否被其他学生使用
        var existingStudent = _dataStore.GetStudentByStudentNo(request.StudentNo);
        if (existingStudent != null && existingStudent.Id == id && existingStudent.Status == 1)
        {
            throw new BusinessException("学号已被其他学生使用");
        }

        student.StudentNo = request.StudentNo;
        student.Name = request.Name;
        student.Phone = request.Phone;
        student.Email = request.Email;
        student.Gender = request.Gender;
        student.BirthDate = request.BirthDate;
        student.Address = request.Address;
        student.Remark = request.Remark;

        var updated = _dataStore.UpdateStudent(student);
        return Task.FromResult(MapToDto(updated!));
    }

    public Task DeleteAsync(long id)
    {
        var student = _dataStore.GetStudentById(id);
        if (student == null || student.Status != 1)
        {
            throw new NotFoundException("学生不存在");
        }

        // 软删除
        student.Status = 0;
        _dataStore.UpdateStudent(student);
        return Task.CompletedTask;
    }

    private static StudentDto MapToDto(Student student)
    {
        return new StudentDto
        {
            Id = student.Id,
            StudentNo = student.StudentNo,
            Name = student.Name,
            Phone = student.Phone,
            Email = student.Email,
            Gender = student.Gender,
            BirthDate = student.BirthDate,
            Address = student.Address,
            Remark = student.Remark,
            Status = student.Status,
            CreatedAt = student.CreatedAt,
            UpdatedAt = student.UpdatedAt
        };
    }
}

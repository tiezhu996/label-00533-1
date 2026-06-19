using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Attributes;
using StudentManagement.DTOs.Common;
using StudentManagement.DTOs.Student;
using StudentManagement.Services;

namespace StudentManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    /// <summary>
    /// 获取学生列表
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<StudentDto>>>> GetList([FromQuery] StudentQueryRequest request)
    {
        var result = await _studentService.GetListAsync(request);
        return Ok(ApiResponse<PagedResult<StudentDto>>.Success(result));
    }

    /// <summary>
    /// 获取学生详情
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> GetById(long id)
    {
        var result = await _studentService.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound(ApiResponse<StudentDto>.Fail("学生不存在", 404));
        }
        return Ok(ApiResponse<StudentDto>.Success(result));
    }

    /// <summary>
    /// 新增学生
    /// </summary>
    [HttpPost]
    [OperationLog("学生管理", "新增", "新增学生信息")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> Create([FromBody] CreateStudentRequest request)
    {
        var result = await _studentService.CreateAsync(request);
        return Ok(ApiResponse<StudentDto>.Success(result, "新增成功"));
    }

    /// <summary>
    /// 修改学生
    /// </summary>
    [HttpPut("{id}")]
    [OperationLog("学生管理", "修改", "修改学生信息")]
    public async Task<ActionResult<ApiResponse<StudentDto>>> Update(long id, [FromBody] UpdateStudentRequest request)
    {
        var result = await _studentService.UpdateAsync(id, request);
        return Ok(ApiResponse<StudentDto>.Success(result, "修改成功"));
    }

    /// <summary>
    /// 删除学生
    /// </summary>
    [HttpDelete("{id}")]
    [OperationLog("学生管理", "删除", "删除学生信息")]
    public async Task<ActionResult<ApiResponse>> Delete(long id)
    {
        await _studentService.DeleteAsync(id);
        return Ok(ApiResponse.Success("删除成功"));
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs.Common;
using StudentManagement.DTOs.Log;
using StudentManagement.Services;

namespace StudentManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OperationLogController : ControllerBase
{
    private readonly IOperationLogService _logService;

    public OperationLogController(IOperationLogService logService)
    {
        _logService = logService;
    }

    /// <summary>
    /// 获取操作日志列表
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<OperationLogDto>>>> GetList([FromQuery] LogQueryRequest request)
    {
        var result = await _logService.GetListAsync(request);
        return Ok(ApiResponse<PagedResult<OperationLogDto>>.Success(result));
    }
}

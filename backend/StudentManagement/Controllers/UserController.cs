using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Attributes;
using StudentManagement.DTOs.Common;
using StudentManagement.DTOs.User;
using StudentManagement.Services;

namespace StudentManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// 获取用户列表
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<UserDto>>>> GetList([FromQuery] UserQueryRequest request)
    {
        var result = await _userService.GetListAsync(request);
        return Ok(ApiResponse<PagedResult<UserDto>>.Success(result));
    }

    /// <summary>
    /// 获取用户详情
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetById(long id)
    {
        var result = await _userService.GetByIdAsync(id);
        if (result == null)
        {
            return NotFound(ApiResponse<UserDto>.Fail("用户不存在", 404));
        }
        return Ok(ApiResponse<UserDto>.Success(result));
    }

    /// <summary>
    /// 获取当前用户信息
    /// </summary>
    [HttpGet("current")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetCurrentUser()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(ApiResponse<UserDto>.Fail("未授权", 401));
        }

        var result = await _userService.GetByIdAsync(userId);
        if (result == null)
        {
            return NotFound(ApiResponse<UserDto>.Fail("用户不存在", 404));
        }
        return Ok(ApiResponse<UserDto>.Success(result));
    }

    /// <summary>
    /// 新增用户
    /// </summary>
    [HttpPost]
    [OperationLog("用户管理", "新增", "新增用户")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Create([FromBody] CreateUserRequest request)
    {
        var result = await _userService.CreateAsync(request);
        return Ok(ApiResponse<UserDto>.Success(result, "新增成功"));
    }

    /// <summary>
    /// 修改用户
    /// </summary>
    [HttpPut("{id}")]
    [OperationLog("用户管理", "修改", "修改用户信息")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Update(long id, [FromBody] UpdateUserRequest request)
    {
        var result = await _userService.UpdateAsync(id, request);
        return Ok(ApiResponse<UserDto>.Success(result, "修改成功"));
    }

    /// <summary>
    /// 删除用户
    /// </summary>
    [HttpDelete("{id}")]
    [OperationLog("用户管理", "删除", "删除用户")]
    public async Task<ActionResult<ApiResponse>> Delete(long id)
    {
        await _userService.DeleteAsync(id);
        return Ok(ApiResponse.Success("删除成功"));
    }

    /// <summary>
    /// 修改密码
    /// </summary>
    [HttpPut("password")]
    [OperationLog("用户管理", "修改密码", "修改密码")]
    public async Task<ActionResult<ApiResponse>> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !long.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(ApiResponse.Fail("未授权", 401));
        }

        await _userService.ChangePasswordAsync(userId, request);
        return Ok(ApiResponse.Success("密码修改成功"));
    }

    /// <summary>
    /// 重置密码
    /// </summary>
    [HttpPut("{id}/reset-password")]
    [OperationLog("用户管理", "重置密码", "重置用户密码")]
    public async Task<ActionResult<ApiResponse>> ResetPassword(long id, [FromBody] ResetPasswordRequest request)
    {
        await _userService.ResetPasswordAsync(id, request.NewPassword);
        return Ok(ApiResponse.Success("密码重置成功"));
    }
}

public class ResetPasswordRequest
{
    public string NewPassword { get; set; } = "123456";
}

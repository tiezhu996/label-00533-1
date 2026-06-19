using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Attributes;
using StudentManagement.DTOs.Auth;
using StudentManagement.DTOs.Common;
using StudentManagement.Services;

namespace StudentManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// 获取验证码
    /// </summary>
    [HttpGet("captcha")]
    [AllowAnonymous]
    public ActionResult<ApiResponse<CaptchaResponse>> GetCaptcha()
    {
        var result = _authService.GetCaptcha();
        return Ok(ApiResponse<CaptchaResponse>.Success(result));
    }

    /// <summary>
    /// 用户登录
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [OperationLog("认证", "登录", "用户登录")]
    public async Task<ActionResult<ApiResponse<LoginResponse>>> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        return Ok(ApiResponse<LoginResponse>.Success(result, "登录成功"));
    }

    /// <summary>
    /// 用户注册
    /// </summary>
    [HttpPost("register")]
    [AllowAnonymous]
    [OperationLog("认证", "注册", "用户注册")]
    public async Task<ActionResult<ApiResponse<RegisterResponse>>> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        return Ok(ApiResponse<RegisterResponse>.Success(result, "注册成功"));
    }
}

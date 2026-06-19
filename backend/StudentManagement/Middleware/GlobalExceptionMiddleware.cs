using System.Text.Json;
using StudentManagement.DTOs.Common;
using StudentManagement.Exceptions;

namespace StudentManagement.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json;charset=utf-8";

        ApiResponse response;

        switch (exception)
        {
            case BusinessException businessEx:
                context.Response.StatusCode = businessEx.Code;
                response = ApiResponse.Fail(businessEx.Message, businessEx.Code);
                _logger.LogWarning("业务异常: {Message}", businessEx.Message);
                break;

            case UnauthorizedAccessException:
                context.Response.StatusCode = 401;
                response = ApiResponse.Fail("未授权访问", 401);
                _logger.LogWarning("未授权访问: {Path}", context.Request.Path);
                break;

            default:
                context.Response.StatusCode = 500;
                response = ApiResponse.Error("服务器内部错误，请稍后重试");
                _logger.LogError(exception, "未处理的异常: {Message}", exception.Message);
                break;
        }

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response, jsonOptions));
    }
}

using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using StudentManagement.Attributes;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Middleware;

public class OperationLogMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<OperationLogMiddleware> _logger;

    public OperationLogMiddleware(RequestDelegate next, ILogger<OperationLogMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, BinaryDataStore dataStore)
    {
        var endpoint = context.GetEndpoint();
        var logAttribute = endpoint?.Metadata.GetMetadata<OperationLogAttribute>();

        if (logAttribute == null)
        {
            await _next(context);
            return;
        }

        var stopwatch = Stopwatch.StartNew();
        var requestBody = await GetRequestBody(context.Request);
        
        // 尝试从请求体中提取用户名（用于登录/注册）
        TryExtractUsername(context, requestBody);
        
        var originalBodyStream = context.Response.Body;

        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        Exception? exception = null;
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            exception = ex;
            throw;
        }
        finally
        {
            stopwatch.Stop();

            var responseContent = await GetResponseBody(responseBody);
            context.Response.Body = originalBodyStream;
            await responseBody.CopyToAsync(originalBodyStream);

            try
            {
                var log = new SysOperationLog
                {
                    UserId = GetUserId(context),
                    Username = GetUsername(context),
                    Module = logAttribute.Module,
                    Action = logAttribute.Action,
                    Description = logAttribute.Description,
                    RequestUrl = context.Request.Path,
                    RequestMethod = context.Request.Method,
                    RequestParams = TruncateString(requestBody, 2000),
                    ResponseData = TruncateString(responseContent, 2000),
                    IpAddress = GetClientIp(context),
                    UserAgent = TruncateString(context.Request.Headers.UserAgent.ToString(), 500),
                    ExecutionTime = (int)stopwatch.ElapsedMilliseconds,
                    Status = exception == null && context.Response.StatusCode < 400 ? (sbyte)1 : (sbyte)0,
                    ErrorMessage = exception?.Message
                };

                dataStore.AddLog(log);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "保存操作日志失败");
            }
        }
    }

    private static async Task<string> GetRequestBody(HttpRequest request)
    {
        if (!request.Body.CanSeek)
        {
            request.EnableBuffering();
        }

        request.Body.Position = 0;
        using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        request.Body.Position = 0;
        return body;
    }

    private static async Task<string> GetResponseBody(MemoryStream responseBody)
    {
        responseBody.Position = 0;
        using var reader = new StreamReader(responseBody, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        responseBody.Position = 0;
        return body;
    }

    private static long? GetUserId(HttpContext context)
    {
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
        return userIdClaim != null && long.TryParse(userIdClaim.Value, out var userId) ? userId : null;
    }

    private static string? GetUsername(HttpContext context)
    {
        // 先尝试从认证信息获取
        var username = context.User.FindFirst(ClaimTypes.Name)?.Value;
        if (!string.IsNullOrEmpty(username))
        {
            return username;
        }

        // 如果是登录/注册请求，尝试从请求体获取用户名
        if (context.Items.TryGetValue("RequestUsername", out var requestUsername))
        {
            return requestUsername?.ToString();
        }

        return null;
    }

    private static string GetClientIp(HttpContext context)
    {
        var ip = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (string.IsNullOrEmpty(ip))
        {
            ip = context.Connection.RemoteIpAddress?.ToString();
        }
        return ip ?? "unknown";
    }

    private static string TruncateString(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        return value.Length <= maxLength ? value : value[..maxLength] + "...";
    }

    private static void TryExtractUsername(HttpContext context, string requestBody)
    {
        if (string.IsNullOrEmpty(requestBody)) return;

        try
        {
            using var doc = JsonDocument.Parse(requestBody);
            if (doc.RootElement.TryGetProperty("username", out var usernameElement))
            {
                context.Items["RequestUsername"] = usernameElement.GetString();
            }
        }
        catch
        {
            // 忽略解析错误
        }
    }
}

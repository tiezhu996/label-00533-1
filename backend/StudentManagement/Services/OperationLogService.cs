using StudentManagement.Data;
using StudentManagement.DTOs.Common;
using StudentManagement.DTOs.Log;

namespace StudentManagement.Services;

public class OperationLogService : IOperationLogService
{
    private readonly BinaryDataStore _dataStore;

    public OperationLogService(BinaryDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public Task<PagedResult<OperationLogDto>> GetListAsync(LogQueryRequest request)
    {
        var allLogs = _dataStore.GetAllLogs().AsEnumerable();

        // 用户名筛选
        if (!string.IsNullOrWhiteSpace(request.Username))
        {
            allLogs = allLogs.Where(l => l.Username != null && l.Username.Contains(request.Username));
        }

        // 模块筛选
        if (!string.IsNullOrWhiteSpace(request.Module))
        {
            allLogs = allLogs.Where(l => l.Module == request.Module);
        }

        // 操作类型筛选
        if (!string.IsNullOrWhiteSpace(request.Action))
        {
            allLogs = allLogs.Where(l => l.Action == request.Action);
        }

        // 状态筛选
        if (request.Status.HasValue)
        {
            allLogs = allLogs.Where(l => l.Status == request.Status.Value);
        }

        // 时间范围筛选
        if (request.StartTime.HasValue)
        {
            allLogs = allLogs.Where(l => l.CreatedAt >= request.StartTime.Value);
        }

        if (request.EndTime.HasValue)
        {
            allLogs = allLogs.Where(l => l.CreatedAt <= request.EndTime.Value);
        }

        var total = allLogs.Count();

        var items = allLogs
            .OrderByDescending(l => l.CreatedAt)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(l => new OperationLogDto
            {
                Id = l.Id,
                UserId = l.UserId,
                Username = l.Username,
                Module = l.Module,
                Action = l.Action,
                Description = l.Description,
                RequestUrl = l.RequestUrl,
                RequestMethod = l.RequestMethod,
                IpAddress = l.IpAddress,
                ExecutionTime = l.ExecutionTime,
                Status = l.Status,
                ErrorMessage = l.ErrorMessage,
                CreatedAt = l.CreatedAt
            })
            .ToList();

        return Task.FromResult(new PagedResult<OperationLogDto>
        {
            Items = items,
            Total = total,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        });
    }
}

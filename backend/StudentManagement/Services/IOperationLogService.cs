using StudentManagement.DTOs.Common;
using StudentManagement.DTOs.Log;

namespace StudentManagement.Services;

public interface IOperationLogService
{
    Task<PagedResult<OperationLogDto>> GetListAsync(LogQueryRequest request);
}

using StudentManagement.DTOs.Common;
using StudentManagement.DTOs.User;

namespace StudentManagement.Services;

public interface IUserService
{
    Task<PagedResult<UserDto>> GetListAsync(UserQueryRequest request);
    Task<UserDto?> GetByIdAsync(long id);
    Task<UserDto> CreateAsync(CreateUserRequest request);
    Task<UserDto> UpdateAsync(long id, UpdateUserRequest request);
    Task DeleteAsync(long id);
    Task ChangePasswordAsync(long id, ChangePasswordRequest request);
    Task ResetPasswordAsync(long id, string newPassword);
}

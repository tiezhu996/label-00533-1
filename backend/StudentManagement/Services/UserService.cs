using StudentManagement.Data;
using StudentManagement.DTOs.Common;
using StudentManagement.DTOs.User;
using StudentManagement.Exceptions;
using StudentManagement.Models;
using StudentManagement.Utils;

namespace StudentManagement.Services;

public class UserService : IUserService
{
    private readonly BinaryDataStore _dataStore;

    public UserService(BinaryDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public Task<PagedResult<UserDto>> GetListAsync(UserQueryRequest request)
    {
        var allUsers = _dataStore.GetAllUsers().AsEnumerable();

        // 关键字搜索
        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var keyword = request.Keyword.Trim().ToLower();
            allUsers = allUsers.Where(u =>
                u.Username.ToLower().Contains(keyword) ||
                (u.Nickname != null && u.Nickname.ToLower().Contains(keyword)) ||
                (u.Email != null && u.Email.ToLower().Contains(keyword)));
        }

        // 用户名筛选
        if (!string.IsNullOrWhiteSpace(request.Username))
        {
            allUsers = allUsers.Where(u => u.Username.Contains(request.Username));
        }

        // 状态筛选
        if (request.Status.HasValue)
        {
            allUsers = allUsers.Where(u => u.Status == request.Status.Value);
        }

        var total = allUsers.Count();

        var items = allUsers
            .OrderByDescending(u => u.CreatedAt)
            .Skip((request.PageIndex - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => MapToDto(u))
            .ToList();

        return Task.FromResult(new PagedResult<UserDto>
        {
            Items = items,
            Total = total,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize
        });
    }

    public Task<UserDto?> GetByIdAsync(long id)
    {
        var user = _dataStore.GetUserById(id);
        return Task.FromResult(user == null ? null : MapToDto(user));
    }

    public Task<UserDto> CreateAsync(CreateUserRequest request)
    {
        // 检查用户名是否已存在
        var existingUser = _dataStore.GetUserByUsername(request.Username);
        if (existingUser != null)
        {
            throw new BusinessException("用户名已存在");
        }

        var user = new SysUser
        {
            Username = request.Username,
            Password = PasswordHelper.HashPassword(request.Password),
            Nickname = request.Nickname ?? request.Username,
            Email = request.Email,
            Phone = request.Phone,
            Role = request.Role,
            Status = request.Status
        };

        var created = _dataStore.AddUser(user);
        return Task.FromResult(MapToDto(created));
    }

    public Task<UserDto> UpdateAsync(long id, UpdateUserRequest request)
    {
        var user = _dataStore.GetUserById(id);
        if (user == null)
        {
            throw new NotFoundException("用户不存在");
        }

        if (request.Nickname != null)
            user.Nickname = request.Nickname;
        if (request.Email != null)
            user.Email = request.Email;
        if (request.Phone != null)
            user.Phone = request.Phone;
        if (request.Role.HasValue)
        {
            // admin用户角色不能被修改
            if (user.Username != "admin")
            {
                user.Role = request.Role.Value;
            }
        }
        if (request.Status.HasValue)
        {
            // admin用户不能被禁用
            if (user.Username == "admin" && request.Status.Value == 0)
            {
                throw new BusinessException("不能禁用管理员账号");
            }
            user.Status = request.Status.Value;
        }

        var updated = _dataStore.UpdateUser(user);
        return Task.FromResult(MapToDto(updated!));
    }

    public Task DeleteAsync(long id)
    {
        var user = _dataStore.GetUserById(id);
        if (user == null)
        {
            throw new NotFoundException("用户不存在");
        }

        // 不允许删除admin用户
        if (user.Username == "admin")
        {
            throw new BusinessException("不能删除管理员账号");
        }

        _dataStore.DeleteUser(id);
        return Task.CompletedTask;
    }

    public Task ChangePasswordAsync(long id, ChangePasswordRequest request)
    {
        var user = _dataStore.GetUserById(id);
        if (user == null)
        {
            throw new NotFoundException("用户不存在");
        }

        // 验证原密码
        if (!PasswordHelper.VerifyPassword(request.OldPassword, user.Password))
        {
            throw new BusinessException("原密码错误");
        }

        _dataStore.UpdateUserPassword(id, PasswordHelper.HashPassword(request.NewPassword));
        return Task.CompletedTask;
    }

    public Task ResetPasswordAsync(long id, string newPassword)
    {
        var user = _dataStore.GetUserById(id);
        if (user == null)
        {
            throw new NotFoundException("用户不存在");
        }

        _dataStore.UpdateUserPassword(id, PasswordHelper.HashPassword(newPassword));
        return Task.CompletedTask;
    }

    private static UserDto MapToDto(SysUser user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Nickname = user.Nickname,
            Email = user.Email,
            Phone = user.Phone,
            Avatar = user.Avatar,
            Role = user.Role,
            Status = user.Status,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}

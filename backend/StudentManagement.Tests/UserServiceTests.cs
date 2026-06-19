using Microsoft.Extensions.Configuration;
using StudentManagement.Data;
using StudentManagement.DTOs.User;
using StudentManagement.Exceptions;
using StudentManagement.Models;
using StudentManagement.Services;
using StudentManagement.Utils;

namespace StudentManagement.Tests;

public class UserServiceTests : IDisposable
{
    private readonly string _testDataDir;
    private readonly BinaryDataStore _dataStore;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _testDataDir = Path.Combine(Path.GetTempPath(), $"test_user_svc_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_testDataDir);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DataStore:Directory"] = _testDataDir
            })
            .Build();

        _dataStore = new BinaryDataStore(config);
        _userService = new UserService(_dataStore);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDataDir))
        {
            Directory.Delete(_testDataDir, true);
        }
    }

    #region Admin账号保护测试

    [Fact]
    public async Task UpdateAsync_DisableAdmin_ShouldThrowException()
    {
        var admin = new SysUser
        {
            Username = "admin",
            Password = PasswordHelper.HashPassword("admin123"),
            Nickname = "管理员",
            Role = 1,
            Status = 1
        };
        _dataStore.AddUser(admin);

        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _userService.UpdateAsync(admin.Id, new UpdateUserRequest { Status = 0 }));

        Assert.Equal("不能禁用管理员账号", ex.Message);

        var updatedAdmin = _dataStore.GetUserByUsername("admin");
        Assert.NotNull(updatedAdmin);
        Assert.Equal(1, updatedAdmin.Status);
    }

    [Fact]
    public async Task UpdateAsync_EnableAdmin_ShouldSucceed()
    {
        var admin = new SysUser
        {
            Username = "admin",
            Password = PasswordHelper.HashPassword("admin123"),
            Nickname = "管理员",
            Role = 1,
            Status = 0
        };
        _dataStore.AddUser(admin);

        var result = await _userService.UpdateAsync(admin.Id, new UpdateUserRequest { Status = 1 });

        Assert.NotNull(result);
        Assert.Equal(1, result.Status);
    }

    [Fact]
    public async Task UpdateAsync_DisableNormalUser_ShouldSucceed()
    {
        var user = new SysUser
        {
            Username = "normaluser",
            Password = PasswordHelper.HashPassword("123456"),
            Role = 0,
            Status = 1
        };
        _dataStore.AddUser(user);

        var result = await _userService.UpdateAsync(user.Id, new UpdateUserRequest { Status = 0 });

        Assert.NotNull(result);
        Assert.Equal(0, result.Status);
    }

    [Fact]
    public async Task UpdateAsync_ApprovePendingUser_ShouldSetEnabled()
    {
        var user = new SysUser
        {
            Username = "pendinguser",
            Password = PasswordHelper.HashPassword("123456"),
            Role = 0,
            Status = 2
        };
        _dataStore.AddUser(user);

        var result = await _userService.UpdateAsync(user.Id, new UpdateUserRequest { Status = 1 });

        Assert.NotNull(result);
        Assert.Equal(1, result.Status);
    }

    [Fact]
    public async Task UpdateAsync_RejectPendingUser_ShouldSetDisabled()
    {
        var user = new SysUser
        {
            Username = "rejectuser",
            Password = PasswordHelper.HashPassword("123456"),
            Role = 0,
            Status = 2
        };
        _dataStore.AddUser(user);

        var result = await _userService.UpdateAsync(user.Id, new UpdateUserRequest { Status = 0 });

        Assert.NotNull(result);
        Assert.Equal(0, result.Status);
    }

    #endregion

    #region 用户CRUD测试

    [Fact]
    public async Task CreateAsync_ValidUser_ShouldSucceed()
    {
        var result = await _userService.CreateAsync(new CreateUserRequest
        {
            Username = "newuser",
            Password = "123456",
            Nickname = "NewUser",
            Role = 0,
            Status = 1
        });

        Assert.NotNull(result);
        Assert.Equal("newuser", result.Username);
        Assert.Equal(1, result.Status);
    }

    [Fact]
    public async Task DeleteAdmin_ShouldThrowException()
    {
        var admin = new SysUser
        {
            Username = "admin",
            Password = PasswordHelper.HashPassword("admin123"),
            Role = 1,
            Status = 1
        };
        _dataStore.AddUser(admin);

        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _userService.DeleteAsync(admin.Id));

        Assert.Equal("不能删除管理员账号", ex.Message);
    }

    #endregion
}

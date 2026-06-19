using Microsoft.Extensions.Configuration;
using StudentManagement.Data;
using StudentManagement.DTOs.Auth;
using StudentManagement.Exceptions;
using StudentManagement.Models;
using StudentManagement.Services;
using StudentManagement.Utils;

namespace StudentManagement.Tests;

public class AuthServiceTests : IDisposable
{
    private readonly string _testDataDir;
    private readonly BinaryDataStore _dataStore;
    private readonly JwtHelper _jwtHelper;
    private readonly CaptchaHelper _captchaHelper;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _testDataDir = Path.Combine(Path.GetTempPath(), $"test_student_mgmt_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_testDataDir);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DataStore:Directory"] = _testDataDir,
                ["Jwt:Secret"] = "YourSuperSecretKeyForJwtTokenGeneration2024!@#$%^&*()",
                ["Jwt:Issuer"] = "StudentManagement",
                ["Jwt:Audience"] = "StudentManagementClient",
                ["Jwt:ExpireMinutes"] = "1440"
            })
            .Build();

        _dataStore = new BinaryDataStore(config);
        _jwtHelper = new JwtHelper(config);
        _captchaHelper = new CaptchaHelper();
        _authService = new AuthService(_dataStore, _jwtHelper, _captchaHelper);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDataDir))
        {
            Directory.Delete(_testDataDir, true);
        }
    }

    private (string captchaKey, string captchaCode) GetValidCaptcha()
    {
        var (key, code, _) = _captchaHelper.GenerateCaptcha();
        return (key, code);
    }

    #region 注册功能测试

    [Fact]
    public async Task RegisterAsync_NewUser_ShouldHavePendingStatus()
    {
        var (key, code) = GetValidCaptcha();
        var request = new RegisterRequest
        {
            Username = "testuser",
            Password = "123456",
            ConfirmPassword = "123456",
            Nickname = "Test",
            CaptchaKey = key,
            CaptchaCode = code
        };

        var result = await _authService.RegisterAsync(request);

        Assert.NotNull(result);
        Assert.Contains("等待管理员审核", result.Message);

        var user = _dataStore.GetUserByUsername("testuser");
        Assert.NotNull(user);
        Assert.Equal(2, user.Status);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateUsername_ShouldThrowException()
    {
        var (key1, code1) = GetValidCaptcha();
        await _authService.RegisterAsync(new RegisterRequest
        {
            Username = "duplicate",
            Password = "123456",
            ConfirmPassword = "123456",
            CaptchaKey = key1,
            CaptchaCode = code1
        });

        var (key2, code2) = GetValidCaptcha();
        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.RegisterAsync(new RegisterRequest
            {
                Username = "duplicate",
                Password = "123456",
                ConfirmPassword = "123456",
                CaptchaKey = key2,
                CaptchaCode = code2
            }));

        Assert.Equal("用户名已存在", ex.Message);
    }

    [Fact]
    public async Task RegisterAsync_WrongCaptcha_ShouldThrowException()
    {
        var request = new RegisterRequest
        {
            Username = "captchauser",
            Password = "123456",
            ConfirmPassword = "123456",
            CaptchaKey = "invalid_key",
            CaptchaCode = "wrong"
        };

        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.RegisterAsync(request));

        Assert.Equal("验证码错误或已过期", ex.Message);
    }

    #endregion

    #region 登录功能测试

    [Fact]
    public async Task LoginAsync_PendingUser_ShouldThrowPendingException()
    {
        var (regKey, regCode) = GetValidCaptcha();
        await _authService.RegisterAsync(new RegisterRequest
        {
            Username = "pendinguser",
            Password = "123456",
            ConfirmPassword = "123456",
            CaptchaKey = regKey,
            CaptchaCode = regCode
        });

        var (loginKey, loginCode) = GetValidCaptcha();
        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(new LoginRequest
            {
                Username = "pendinguser",
                Password = "123456",
                CaptchaKey = loginKey,
                CaptchaCode = loginCode
            }));

        Assert.Equal("账号待审核，请等待管理员审核", ex.Message);
    }

    [Fact]
    public async Task LoginAsync_EnabledUser_ShouldSucceed()
    {
        var user = new SysUser
        {
            Username = "enableduser",
            Password = PasswordHelper.HashPassword("123456"),
            Role = 0,
            Status = 1
        };
        _dataStore.AddUser(user);

        var (key, code) = GetValidCaptcha();
        var result = await _authService.LoginAsync(new LoginRequest
        {
            Username = "enableduser",
            Password = "123456",
            CaptchaKey = key,
            CaptchaCode = code
        });

        Assert.NotNull(result);
        Assert.NotNull(result.Token);
        Assert.Equal("enableduser", result.Username);
    }

    [Fact]
    public async Task LoginAsync_DisabledUser_ShouldThrowDisabledException()
    {
        var user = new SysUser
        {
            Username = "disableduser",
            Password = PasswordHelper.HashPassword("123456"),
            Role = 0,
            Status = 0
        };
        _dataStore.AddUser(user);

        var (key, code) = GetValidCaptcha();
        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(new LoginRequest
            {
                Username = "disableduser",
                Password = "123456",
                CaptchaKey = key,
                CaptchaCode = code
            }));

        Assert.Equal("账号已被禁用", ex.Message);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ShouldThrowException()
    {
        var user = new SysUser
        {
            Username = "pwduser",
            Password = PasswordHelper.HashPassword("123456"),
            Role = 0,
            Status = 1
        };
        _dataStore.AddUser(user);

        var (key, code) = GetValidCaptcha();
        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(new LoginRequest
            {
                Username = "pwduser",
                Password = "wrongpassword",
                CaptchaKey = key,
                CaptchaCode = code
            }));

        Assert.Equal("用户名或密码错误", ex.Message);
    }

    [Fact]
    public async Task LoginAsync_NonexistentUser_ShouldThrowException()
    {
        var (key, code) = GetValidCaptcha();
        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(new LoginRequest
            {
                Username = "nonexistent",
                Password = "123456",
                CaptchaKey = key,
                CaptchaCode = code
            }));

        Assert.Equal("用户名或密码错误", ex.Message);
    }

    #endregion

    #region 完整流程测试：注册 → 审核通过 → 登录

    [Fact]
    public async Task RegisterThenApproveThenLogin_ShouldSucceed()
    {
        var (regKey, regCode) = GetValidCaptcha();
        await _authService.RegisterAsync(new RegisterRequest
        {
            Username = "approvetest",
            Password = "123456",
            ConfirmPassword = "123456",
            Nickname = "ApproveTest",
            CaptchaKey = regKey,
            CaptchaCode = regCode
        });

        var registeredUser = _dataStore.GetUserByUsername("approvetest");
        Assert.NotNull(registeredUser);
        Assert.Equal(2, registeredUser.Status);

        registeredUser.Status = 1;
        _dataStore.UpdateUser(registeredUser);

        var (loginKey, loginCode) = GetValidCaptcha();
        var result = await _authService.LoginAsync(new LoginRequest
        {
            Username = "approvetest",
            Password = "123456",
            CaptchaKey = loginKey,
            CaptchaCode = loginCode
        });

        Assert.NotNull(result);
        Assert.NotNull(result.Token);
        Assert.Equal("approvetest", result.Username);
    }

    [Fact]
    public async Task RegisterThenRejectThenLogin_ShouldBeDisabled()
    {
        var (regKey, regCode) = GetValidCaptcha();
        await _authService.RegisterAsync(new RegisterRequest
        {
            Username = "rejecttest",
            Password = "123456",
            ConfirmPassword = "123456",
            CaptchaKey = regKey,
            CaptchaCode = regCode
        });

        var registeredUser = _dataStore.GetUserByUsername("rejecttest");
        Assert.NotNull(registeredUser);
        registeredUser.Status = 0;
        _dataStore.UpdateUser(registeredUser);

        var (loginKey, loginCode) = GetValidCaptcha();
        var ex = await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(new LoginRequest
            {
                Username = "rejecttest",
                Password = "123456",
                CaptchaKey = loginKey,
                CaptchaCode = loginCode
            }));

        Assert.Equal("账号已被禁用", ex.Message);
    }

    #endregion
}

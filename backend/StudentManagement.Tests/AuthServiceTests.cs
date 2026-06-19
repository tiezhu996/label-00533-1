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
    private readonly string _tempDir;
    private readonly BinaryDataStore _dataStore;
    private readonly JwtHelper _jwtHelper;
    private readonly CaptchaHelper _captchaHelper;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"test_auth_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);

        var inMemorySettings = new Dictionary<string, string>
        {
            { "Jwt:Secret", "ThisIsAVeryLongSecretKeyForTestingPurposes1234567890" },
            { "Jwt:Issuer", "TestIssuer" },
            { "Jwt:Audience", "TestAudience" },
            { "Jwt:ExpireMinutes", "1440" },
            { "DataStore:Directory", _tempDir }
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        _dataStore = new BinaryDataStore(configuration);
        _jwtHelper = new JwtHelper(configuration);
        _captchaHelper = new CaptchaHelper();
        _authService = new AuthService(_dataStore, _jwtHelper, _captchaHelper);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, true);
        }
        catch { }
    }

    #region 注册测试用例

    [Fact]
    public async Task RegisterAsync_NewUser_StatusShouldBePendingApproval()
    {
        var (captchaKey, captchaCode, _) = _captchaHelper.GenerateCaptcha();

        var registerRequest = new RegisterRequest
        {
            Username = "testuser001",
            Password = "test123456",
            ConfirmPassword = "test123456",
            Nickname = "Test User",
            Email = "yDIk@qXBvo2z.Nrs",
            Phone = "NOkT4YYwjyD",
            CaptchaKey = captchaKey,
            CaptchaCode = captchaCode
        };

        var result = await _authService.RegisterAsync(registerRequest);

        Assert.Equal("注册成功，请等待管理员审核", result.Message);

        var savedUser = _dataStore.GetUserByUsername("testuser001");
        Assert.NotNull(savedUser);
        Assert.Equal(2, savedUser!.Status);
        Assert.Equal("testuser001", savedUser.Username);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateUsername_ThrowsException()
    {
        _dataStore.AddUser(new SysUser
        {
            Username = "existinguser",
            Password = BCrypt.Net.BCrypt.HashPassword("password"),
            Status = 1
        });

        var (captchaKey, captchaCode, _) = _captchaHelper.GenerateCaptcha();

        var registerRequest = new RegisterRequest
        {
            Username = "existinguser",
            Password = "test123456",
            ConfirmPassword = "test123456",
            CaptchaKey = captchaKey,
            CaptchaCode = captchaCode
        };

        var exception = await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.RegisterAsync(registerRequest));

        Assert.Equal("用户名已存在", exception.Message);
    }

    #endregion

    #region 登录测试用例

    [Fact]
    public async Task LoginAsync_EnabledUser_SucceedsAndReturnsToken()
    {
        var password = "test123456";
        _dataStore.AddUser(new SysUser
        {
            Username = "enableduser",
            Password = BCrypt.Net.BCrypt.HashPassword(password),
            Nickname = "Enabled User",
            Role = 0,
            Status = 1
        });

        var (captchaKey, captchaCode, _) = _captchaHelper.GenerateCaptcha();

        var loginRequest = new LoginRequest
        {
            Username = "enableduser",
            Password = password,
            CaptchaKey = captchaKey,
            CaptchaCode = captchaCode
        };

        var result = await _authService.LoginAsync(loginRequest);

        Assert.NotNull(result);
        Assert.NotNull(result.Token);
        Assert.Equal("enableduser", result.Username);
    }

    [Fact]
    public async Task LoginAsync_PendingApprovalUser_ThrowsBusinessException()
    {
        var password = "test123456";
        _dataStore.AddUser(new SysUser
        {
            Username = "pendinguser",
            Password = BCrypt.Net.BCrypt.HashPassword(password),
            Nickname = "Pending User",
            Role = 0,
            Status = 2
        });

        var (captchaKey, captchaCode, _) = _captchaHelper.GenerateCaptcha();

        var loginRequest = new LoginRequest
        {
            Username = "pendinguser",
            Password = password,
            CaptchaKey = captchaKey,
            CaptchaCode = captchaCode
        };

        var exception = await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(loginRequest));

        Assert.Equal("账号待审核，请等待管理员审核", exception.Message);
    }

    [Fact]
    public async Task LoginAsync_DisabledUser_ThrowsBusinessException()
    {
        var password = "test123456";
        _dataStore.AddUser(new SysUser
        {
            Username = "disableduser",
            Password = BCrypt.Net.BCrypt.HashPassword(password),
            Nickname = "Disabled User",
            Role = 0,
            Status = 0
        });

        var (captchaKey, captchaCode, _) = _captchaHelper.GenerateCaptcha();

        var loginRequest = new LoginRequest
        {
            Username = "disableduser",
            Password = password,
            CaptchaKey = captchaKey,
            CaptchaCode = captchaCode
        };

        var exception = await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(loginRequest));

        Assert.Equal("账号已被禁用", exception.Message);
    }

    [Fact]
    public async Task LoginAsync_NonExistentUser_ThrowsBusinessException()
    {
        var (captchaKey, captchaCode, _) = _captchaHelper.GenerateCaptcha();

        var loginRequest = new LoginRequest
        {
            Username = "nonexistent",
            Password = "anypassword",
            CaptchaKey = captchaKey,
            CaptchaCode = captchaCode
        };

        var exception = await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(loginRequest));

        Assert.Equal("用户名或密码错误", exception.Message);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ThrowsBusinessException()
    {
        var correctPassword = "correctpassword";
        _dataStore.AddUser(new SysUser
        {
            Username = "testuser",
            Password = BCrypt.Net.BCrypt.HashPassword(correctPassword),
            Status = 1
        });

        var (captchaKey, captchaCode, _) = _captchaHelper.GenerateCaptcha();

        var loginRequest = new LoginRequest
        {
            Username = "testuser",
            Password = "wrongpassword",
            CaptchaKey = captchaKey,
            CaptchaCode = captchaCode
        };

        var exception = await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(loginRequest));

        Assert.Equal("用户名或密码错误", exception.Message);
    }

    #endregion

    #region 完整流程测试：注册后立刻登录（Bug修复验证）

    [Fact]
    public async Task RegisterThenLogin_NewlyRegisteredUser_ShouldBeBlockedPendingApproval()
    {
        var password = "password123";

        var (regCaptchaKey, regCaptchaCode, _) = _captchaHelper.GenerateCaptcha();
        var registerRequest = new RegisterRequest
        {
            Username = "newstudent",
            Password = password,
            ConfirmPassword = password,
            Nickname = "New Student",
            CaptchaKey = regCaptchaKey,
            CaptchaCode = regCaptchaCode
        };

        var registerResult = await _authService.RegisterAsync(registerRequest);
        Assert.NotNull(registerResult);

        var savedUser = _dataStore.GetUserByUsername("newstudent");
        Assert.NotNull(savedUser);
        Assert.Equal(2, savedUser!.Status);

        var (loginCaptchaKey, loginCaptchaCode, _) = _captchaHelper.GenerateCaptcha();
        var loginRequest = new LoginRequest
        {
            Username = "newstudent",
            Password = password,
            CaptchaKey = loginCaptchaKey,
            CaptchaCode = loginCaptchaCode
        };

        var exception = await Assert.ThrowsAsync<BusinessException>(() =>
            _authService.LoginAsync(loginRequest));

        Assert.Equal("账号待审核，请等待管理员审核", exception.Message);
    }

    [Fact]
    public async Task RegisterThenAdminApproveThenLogin_ShouldSucceed()
    {
        var password = "password123";

        var (regCaptchaKey, regCaptchaCode, _) = _captchaHelper.GenerateCaptcha();
        await _authService.RegisterAsync(new RegisterRequest
        {
            Username = "approveduser",
            Password = password,
            ConfirmPassword = password,
            Nickname = "Approved User",
            CaptchaKey = regCaptchaKey,
            CaptchaCode = regCaptchaCode
        });

        var savedUser = _dataStore.GetUserByUsername("approveduser");
        Assert.NotNull(savedUser);
        Assert.Equal(2, savedUser!.Status);

        savedUser.Status = 1;
        _dataStore.UpdateUser(savedUser);

        var (loginCaptchaKey, loginCaptchaCode, _) = _captchaHelper.GenerateCaptcha();
        var result = await _authService.LoginAsync(new LoginRequest
        {
            Username = "approveduser",
            Password = password,
            CaptchaKey = loginCaptchaKey,
            CaptchaCode = loginCaptchaCode
        });

        Assert.NotNull(result);
        Assert.NotNull(result.Token);
        Assert.Equal("approveduser", result.Username);
    }

    #endregion
}

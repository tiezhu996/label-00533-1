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
        _testDataDir = Path.Combine(Path.GetTempPath(), $"StudentManagement_Test_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_testDataDir);

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["DataStore:Directory"] = _testDataDir,
                ["Jwt:Secret"] = "ThisIsAVeryLongSecretKeyForTestingPurposesOnly1234567890",
                ["Jwt:Issuer"] = "TestIssuer",
                ["Jwt:Audience"] = "TestAudience",
                ["Jwt:ExpireMinutes"] = "1440"
            })
            .Build();

        _dataStore = new BinaryDataStore(configuration);
        _jwtHelper = new JwtHelper(configuration);
        _captchaHelper = new CaptchaHelper();
        _authService = new AuthService(_dataStore, _jwtHelper, _captchaHelper);
    }

    [Fact]
    public async Task RegisterAsync_NewUser_StatusShouldBePendingApproval()
    {
        var (captchaKey, captchaCode, _) = _captchaHelper.GenerateCaptcha();

        var registerRequest = new RegisterRequest
        {
            Username = "newuser",
            Password = "password123",
            Nickname = "New User",
            Email = "newuser@test.com",
            CaptchaKey = captchaKey,
            CaptchaCode = captchaCode
        };

        var response = await _authService.RegisterAsync(registerRequest);

        Assert.Equal("注册成功，请等待管理员审核", response.Message);

        var createdUser = _dataStore.GetUserByUsername("newuser");
        Assert.NotNull(createdUser);
        Assert.Equal(2, createdUser.Status);
    }

    [Fact]
    public async Task LoginAsync_PendingApprovalUser_ShouldThrowBusinessException()
    {
        var (registerKey, registerCode, _) = _captchaHelper.GenerateCaptcha();
        await _authService.RegisterAsync(new RegisterRequest
        {
            Username = "pendinguser",
            Password = "testpass123",
            Nickname = "Pending User",
            CaptchaKey = registerKey,
            CaptchaCode = registerCode
        });

        var user = _dataStore.GetUserByUsername("pendinguser");
        Assert.NotNull(user);
        Assert.Equal(2, user.Status);

        var (loginKey, loginCode, _) = _captchaHelper.GenerateCaptcha();
        var loginRequest = new LoginRequest
        {
            Username = "pendinguser",
            Password = "testpass123",
            CaptchaKey = loginKey,
            CaptchaCode = loginCode
        };

        var exception = await Assert.ThrowsAsync<BusinessException>(
            () => _authService.LoginAsync(loginRequest));
        Assert.Equal("账号待审核，请等待管理员审核", exception.Message);
    }

    [Fact]
    public async Task LoginAsync_DisabledUser_ShouldThrowBusinessException()
    {
        var disabledUser = new SysUser
        {
            Username = "disableduser",
            Password = PasswordHelper.HashPassword("testpass123"),
            Nickname = "Disabled User",
            Role = 0,
            Status = 0
        };
        _dataStore.AddUser(disabledUser);

        var (loginKey, loginCode, _) = _captchaHelper.GenerateCaptcha();
        var loginRequest = new LoginRequest
        {
            Username = "disableduser",
            Password = "testpass123",
            CaptchaKey = loginKey,
            CaptchaCode = loginCode
        };

        var exception = await Assert.ThrowsAsync<BusinessException>(
            () => _authService.LoginAsync(loginRequest));
        Assert.Equal("账号已被禁用", exception.Message);
    }

    [Fact]
    public async Task LoginAsync_ApprovedUser_ShouldLoginSuccessfully()
    {
        var approvedUser = new SysUser
        {
            Username = "approveduser",
            Password = PasswordHelper.HashPassword("testpass123"),
            Nickname = "Approved User",
            Role = 0,
            Status = 1
        };
        _dataStore.AddUser(approvedUser);

        var (loginKey, loginCode, _) = _captchaHelper.GenerateCaptcha();
        var loginRequest = new LoginRequest
        {
            Username = "approveduser",
            Password = "testpass123",
            CaptchaKey = loginKey,
            CaptchaCode = loginCode
        };

        var response = await _authService.LoginAsync(loginRequest);

        Assert.NotNull(response);
        Assert.NotEmpty(response.Token);
        Assert.Equal("approveduser", response.Username);
    }

    [Fact]
    public async Task RegisterThenApproveThenLogin_ShouldWorkCorrectly()
    {
        var (registerKey, registerCode, _) = _captchaHelper.GenerateCaptcha();
        await _authService.RegisterAsync(new RegisterRequest
        {
            Username = "approvetest",
            Password = "testpass123",
            Nickname = "Approve Test",
            CaptchaKey = registerKey,
            CaptchaCode = registerCode
        });

        var user = _dataStore.GetUserByUsername("approvetest");
        Assert.NotNull(user);
        Assert.Equal(2, user.Status);

        var (pendingKey, pendingCode, _) = _captchaHelper.GenerateCaptcha();
        var pendingLogin = new LoginRequest
        {
            Username = "approvetest",
            Password = "testpass123",
            CaptchaKey = pendingKey,
            CaptchaCode = pendingCode
        };
        await Assert.ThrowsAsync<BusinessException>(() => _authService.LoginAsync(pendingLogin));

        user.Status = 1;
        _dataStore.UpdateUser(user);

        var (approvedKey, approvedCode, _) = _captchaHelper.GenerateCaptcha();
        var approvedLogin = new LoginRequest
        {
            Username = "approvetest",
            Password = "testpass123",
            CaptchaKey = approvedKey,
            CaptchaCode = approvedCode
        };
        var response = await _authService.LoginAsync(approvedLogin);

        Assert.NotNull(response);
        Assert.NotEmpty(response.Token);
        Assert.Equal("approvetest", response.Username);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDataDir))
        {
            Directory.Delete(_testDataDir, true);
        }
    }
}

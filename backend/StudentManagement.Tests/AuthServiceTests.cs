using Microsoft.Extensions.Configuration;
using StudentManagement.Data;
using StudentManagement.DTOs.Auth;
using StudentManagement.Exceptions;
using StudentManagement.Services;
using StudentManagement.Utils;
using Xunit;

namespace StudentManagement.Tests;

public class AuthServiceTests : IDisposable
{
    private readonly string _tempDataDir;
    private readonly BinaryDataStore _dataStore;
    private readonly AuthService _authService;
    private readonly CaptchaHelper _captchaHelper;

    public AuthServiceTests()
    {
        _tempDataDir = Path.Combine(Path.GetTempPath(), "sm_tests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDataDir);

        var configData = new Dictionary<string, string?>
        {
            ["DataStore:Directory"] = _tempDataDir,
            ["Jwt:Secret"] = "this_is_a_super_secret_key_for_unit_tests_only_1234567890",
            ["Jwt:Issuer"] = "TestIssuer",
            ["Jwt:Audience"] = "TestAudience",
            ["Jwt:ExpireMinutes"] = "60"
        };
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configData)
            .Build();

        _dataStore = new BinaryDataStore(configuration);
        var jwtHelper = new JwtHelper(configuration);
        _captchaHelper = new CaptchaHelper();
        _authService = new AuthService(_dataStore, jwtHelper, _captchaHelper);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempDataDir))
            {
                Directory.Delete(_tempDataDir, recursive: true);
            }
        }
        catch
        {
        }
    }

    private (string Key, string Code) NewCaptcha()
    {
        var (key, code, _) = _captchaHelper.GenerateCaptcha();
        return (key, code);
    }

    [Fact]
    public async Task RegisterAsync_新注册用户状态应为待审核_2()
    {
        var (key, code) = NewCaptcha();
        var request = new RegisterRequest
        {
            Username = "pending_user",
            Password = "Pwd@12345",
            ConfirmPassword = "Pwd@12345",
            Nickname = "PendingUser",
            CaptchaKey = key,
            CaptchaCode = code
        };

        var response = await _authService.RegisterAsync(request);

        Assert.NotNull(response);
        var user = _dataStore.GetUserByUsername("pending_user");
        Assert.NotNull(user);
        Assert.Equal((sbyte)2, user!.Status);
    }

    [Fact]
    public async Task LoginAsync_新注册用户立即登录应被拦截并提示待审核()
    {
        var (regKey, regCode) = NewCaptcha();
        await _authService.RegisterAsync(new RegisterRequest
        {
            Username = "alice",
            Password = "Pwd@12345",
            ConfirmPassword = "Pwd@12345",
            CaptchaKey = regKey,
            CaptchaCode = regCode
        });

        var (loginKey, loginCode) = NewCaptcha();
        var loginRequest = new LoginRequest
        {
            Username = "alice",
            Password = "Pwd@12345",
            CaptchaKey = loginKey,
            CaptchaCode = loginCode
        };

        var ex = await Assert.ThrowsAsync<BusinessException>(
            () => _authService.LoginAsync(loginRequest));
        Assert.Contains("待审核", ex.Message);
    }

    [Fact]
    public async Task LoginAsync_审核通过的用户应能正常登录()
    {
        var (regKey, regCode) = NewCaptcha();
        await _authService.RegisterAsync(new RegisterRequest
        {
            Username = "bob",
            Password = "Pwd@12345",
            ConfirmPassword = "Pwd@12345",
            CaptchaKey = regKey,
            CaptchaCode = regCode
        });

        var user = _dataStore.GetUserByUsername("bob")!;
        user.Status = 1;
        _dataStore.UpdateUser(user);

        var (loginKey, loginCode) = NewCaptcha();
        var response = await _authService.LoginAsync(new LoginRequest
        {
            Username = "bob",
            Password = "Pwd@12345",
            CaptchaKey = loginKey,
            CaptchaCode = loginCode
        });

        Assert.NotNull(response);
        Assert.False(string.IsNullOrEmpty(response.Token));
        Assert.Equal("bob", response.Username);
    }

    [Fact]
    public async Task LoginAsync_被禁用用户登录应被拦截()
    {
        var (regKey, regCode) = NewCaptcha();
        await _authService.RegisterAsync(new RegisterRequest
        {
            Username = "carol",
            Password = "Pwd@12345",
            ConfirmPassword = "Pwd@12345",
            CaptchaKey = regKey,
            CaptchaCode = regCode
        });

        var user = _dataStore.GetUserByUsername("carol")!;
        user.Status = 0;
        _dataStore.UpdateUser(user);

        var (loginKey, loginCode) = NewCaptcha();
        var ex = await Assert.ThrowsAsync<BusinessException>(
            () => _authService.LoginAsync(new LoginRequest
            {
                Username = "carol",
                Password = "Pwd@12345",
                CaptchaKey = loginKey,
                CaptchaCode = loginCode
            }));
        Assert.Contains("禁用", ex.Message);
    }
}

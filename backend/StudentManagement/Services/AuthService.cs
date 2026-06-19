using StudentManagement.Data;
using StudentManagement.DTOs.Auth;
using StudentManagement.Exceptions;
using StudentManagement.Models;
using StudentManagement.Utils;

namespace StudentManagement.Services;

public class AuthService : IAuthService
{
    private readonly BinaryDataStore _dataStore;
    private readonly JwtHelper _jwtHelper;
    private readonly CaptchaHelper _captchaHelper;

    public AuthService(BinaryDataStore dataStore, JwtHelper jwtHelper, CaptchaHelper captchaHelper)
    {
        _dataStore = dataStore;
        _jwtHelper = jwtHelper;
        _captchaHelper = captchaHelper;
    }

    public Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        // 验证验证码
        if (!_captchaHelper.ValidateCaptcha(request.CaptchaKey, request.CaptchaCode))
        {
            throw new BusinessException("验证码错误或已过期");
        }

        // 查找用户
        var user = _dataStore.GetUserByUsername(request.Username);
        if (user == null)
        {
            throw new BusinessException("用户名或密码错误");
        }

        // 验证密码
        if (!PasswordHelper.VerifyPassword(request.Password, user.Password))
        {
            throw new BusinessException("用户名或密码错误");
        }

        // 检查用户状态
        if (user.Status == 0)
        {
            throw new BusinessException("账号已被禁用");
        }
        if (user.Status == 2)
        {
            throw new BusinessException("账号待审核，请等待管理员审核");
        }

        // 生成Token
        var token = _jwtHelper.GenerateToken(user.Id, user.Username);

        return Task.FromResult(new LoginResponse
        {
            Token = token,
            UserId = user.Id,
            Username = user.Username,
            Nickname = user.Nickname,
            Avatar = user.Avatar,
            Role = user.Role,
            ExpireTime = _jwtHelper.GetExpireTime()
        });
    }

    public Task<RegisterResponse> RegisterAsync(RegisterRequest request)
    {
        // 验证验证码
        if (!_captchaHelper.ValidateCaptcha(request.CaptchaKey, request.CaptchaCode))
        {
            throw new BusinessException("验证码错误或已过期");
        }

        // 检查用户名是否已存在
        var existingUser = _dataStore.GetUserByUsername(request.Username);
        if (existingUser != null)
        {
            throw new BusinessException("用户名已存在");
        }

        // 创建用户
        var user = new SysUser
        {
            Username = request.Username,
            Password = PasswordHelper.HashPassword(request.Password),
            Nickname = request.Nickname ?? request.Username,
            Email = request.Email,
            Phone = request.Phone,
            Role = 0, // 注册用户默认为普通用户
            Status = 2 // 待审核状态，需管理员审核后才能登录
        };

        _dataStore.AddUser(user);

        return Task.FromResult(new RegisterResponse
        {
            Message = "注册成功，请等待管理员审核"
        });
    }

    public CaptchaResponse GetCaptcha()
    {
        var (key, _, imageBase64) = _captchaHelper.GenerateCaptcha();
        return new CaptchaResponse
        {
            Key = key,
            Image = imageBase64
        };
    }
}

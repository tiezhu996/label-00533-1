namespace StudentManagement.Exceptions;

public class BusinessException : Exception
{
    public int Code { get; }

    public BusinessException(string message, int code = 400) : base(message)
    {
        Code = code;
    }
}

public class UnauthorizedException : BusinessException
{
    public UnauthorizedException(string message = "未授权访问") : base(message, 401)
    {
    }
}

public class ForbiddenException : BusinessException
{
    public ForbiddenException(string message = "禁止访问") : base(message, 403)
    {
    }
}

public class NotFoundException : BusinessException
{
    public NotFoundException(string message = "资源不存在") : base(message, 404)
    {
    }
}

namespace StudentManagement.Attributes;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class OperationLogAttribute : Attribute
{
    public string Module { get; }
    public string Action { get; }
    public string Description { get; }

    public OperationLogAttribute(string module, string action, string description = "")
    {
        Module = module;
        Action = action;
        Description = description;
    }
}

namespace McpSecurityLab.Server.Auth;

public interface ICallerContextAccessor
{
    CallerContext? Current { get; }
    void Set(CallerContext context);
    void Clear();
}

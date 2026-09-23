namespace McpSecurityLab.Server.Auth;

public sealed class CallerContextAccessor : ICallerContextAccessor
{
    private readonly AsyncLocal<CallerContext?> _current = new();

    public CallerContext? Current => _current.Value;

    public void Set(CallerContext context) => _current.Value = context;

    public void Clear() => _current.Value = null;
}

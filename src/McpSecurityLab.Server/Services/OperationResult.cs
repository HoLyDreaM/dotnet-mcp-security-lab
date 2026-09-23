using System.Text.Json;
using McpSecurityLab.Server.Dtos;

namespace McpSecurityLab.Server.Services;

/// <summary>
/// Araç işlem sonuç zarfı — başarı veya kontrollü hata.
/// </summary>
public sealed class OperationResult<T>
{
    public bool Success { get; init; }
    public T? Value { get; init; }
    public ToolErrorDto? Error { get; init; }

    public static OperationResult<T> Ok(T value) => new() { Success = true, Value = value };

    public static OperationResult<T> Fail(string code, string message) =>
        new() { Success = false, Error = new ToolErrorDto { Code = code, Message = message } };

    public string ToJson()
    {
        if (Success)
        {
            return JsonSerializer.Serialize(Value);
        }

        return JsonSerializer.Serialize(Error);
    }
}

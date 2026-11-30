using System.Collections.Generic;

namespace Domain.Exceptions;

public class ApiExceptionsReturn
{
    public string Message { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public string? Detail { get; set; }
    public List<string> Messages { get; set; } = new();

    public ApiExceptionsReturn()
    {
    }

    public ApiExceptionsReturn(string message)
    {
        Message = message;
        Messages.Add(message);
    }

    public ApiExceptionsReturn(int statusCode, string message)
        : this(message)
    {
        StatusCode = statusCode;
    }

    public ApiExceptionsReturn(int statusCode, List<string> messages)
        : this(statusCode, "ورودی نامعتبر است.", messages)
    {
    }

    public ApiExceptionsReturn(int statusCode, string message, List<string> messages)
        : this(statusCode, message, messages, null)
    {
    }

    public ApiExceptionsReturn(
        int statusCode, string message, List<string> messages, string? detail)
    {
        StatusCode = statusCode;
        Message = message;
        Messages = messages ?? new List<string>();
        Detail = detail;
    }

    public ApiExceptionsReturn(int statusCode, string message, string? detail)
        : this(statusCode, message)
    {
        Detail = detail;
    }
}

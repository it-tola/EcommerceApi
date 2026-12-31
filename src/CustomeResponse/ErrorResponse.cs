namespace CustomeResponse;

public class ErrorResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string Message { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

    public static ErrorResponse<T> Fail(string message, int statusCode, T? data = default)
    {
        return new ErrorResponse<T>
        {
            Success = false,
            Data = data,
            Message = message,
            StatusCode = statusCode
        };
    }
}
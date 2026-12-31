using System.Data;

namespace CustomeResponse;

public class ErrorResponse<T>
{
    private bool Success { get; set; }
    private T Data { get; set; }
    private string Message { get; set; }
    private int StatusCode { get; set; }
    private DateTime TimStamp { get; set; } = DateTime.UtcNow;

    public static ErrorResponse<T> ErrorResponse(T Data, string Message, int StatusCode, bool Success, DateTime TimStamp)
    {
        return new ErrorResponse<T>
        {
            Data = Data,
            Message = Message,
            StatusCode = StatusCode,
            Success = Success,
            TimStamp = DateTime.UtcNow

        };
    }

    public static ErrorResponse<T> ErrorRespone(T Data, string Message, bool StatusCode, DateTime TimeStamp)
    {
        return new ErrorResponse<T>
        {
            Data = Data,
            Message = Message,
            StatusCode = StatusCode,
            TimeStamp = DateTime.UtcNow
        };
    }
}
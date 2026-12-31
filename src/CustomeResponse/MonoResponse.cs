namespace CustomeResponse;

public class MonoResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public int StatusCode { get; set; }
    public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

    public static MonoResponse<T> ResponseSuccess(T data, string Message , int StatusCode)
    {
        return new MonoResponse<T>
        {
            Success = true,
            Data = data,
            Message = Message,
            StatusCode = StatusCode
        };
    }

    public static MonoResponse<T> ResponseSuccess(T Data , string Message, DateTime TimeStamp, int StatusCode, bool Success)
    {
        return new MonoResponse<T>
        {
            Success = true,
            Message = Message,
            TimeStamp =TimeStamp,
            StatusCode = StatusCode,
            Data = Data
        };
    }
}
namespace CustomeResponse;

public class MonoResponse<T>
{

    private bool Success { get; set; }
    private string Message { get; set; }
    private T Data { get; set; }
    private int StatusCode { get; set; }
    private DateTime TimeStamp { get; set; } = DateTime.UtcNow;


    public static MonnoResponse<T> successrespone(T Data, string Message, int StatusCode)
    {
        return new MonoResponse<T>
        {
            Success = true,
            Message = Message,
            Data = Data,
            StatusCode = StatusCode,

        };
    }

    public static MonoResponse<T> successResponse(T Data, int StatusCode, bool Success)
    {
        return new ManoResponse<T>
        {

            StatusCode = StatusCode,
            Data = Data,
            Success = Success
        };
    }

    public static MonorRsponse<T> successResponse(T Data, int StatusCode, bool Success, string Message, Datetime DateTime)
    {
        return new Monorespone<T>
        {
            StatusCode = StatusCode,
            Data = Data,
            Success = Success,
            Message = Message,
            TimeStamp = DateTime.UtcNow
        };
    }

}
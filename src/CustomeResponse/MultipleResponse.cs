namespace CustomeResopne;

public class MulitpleResponse<T>
{
    public string Message { get; set; } = string.Empty;

    public bool Success { get; set; }

    public int StatusCode { get; set; }

    public T? Data { get; set; }

    // Pagination
    public int CurrentPage { get; set; }

    public int PageSize { get; set; }

    public long TotalItems { get; set; }

    public int TotalPages { get; set; }

    public bool HasPrevious => CurrentPage > 1;

    public bool HasNext => CurrentPage < TotalPages;

    public static MulitpleResponse<T> PaginationResponse(
        T data,
        string message,
        int statusCode,
        int currentPage,
        int pageSize,
        long totalItems)
    {
        var totalPages = (int)Math.Ceiling(
            (double)totalItems / pageSize
        );

        return new MulitpleResponse<T>
        {
            Data = data,
            Message = message,
            Success = statusCode >= 200 && statusCode < 300,
            StatusCode = statusCode,
            CurrentPage = currentPage,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages
        };
    }
}
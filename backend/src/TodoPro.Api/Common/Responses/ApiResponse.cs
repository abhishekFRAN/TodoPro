namespace TodoPro.Api.Common.Responses;

public class ApiResponse<T>
{
    public bool Status { get; set; }

    public string Message { get; set; } = string.Empty;

    public T? Result { get; set; }

    public List<ApiError> Errors { get; set; } = [];

    public void AddError(string code, string message)
    {
        Status = false;
        Message = message;

        Errors.Add(new ApiError
        {
            Code = code,
            Message = message
        });
    }
    public void AddError(Exception ex)
    {
        AddError("REQUEST_FAILED", ex.Message);
    }

    public static ApiResponse<T> Success(T result, string message)
    {
        return new ApiResponse<T>
        {
            Status = true,
            Message = message,
            Result = result
        };
    }

    public static ApiResponse<T> Failure(
        string message,
        string code)
    {
        return new ApiResponse<T>
        {
            Status = false,
            Message = message,
            Errors =
            [
                new ApiError
                {
                    Code = code,
                    Message = message
                }
            ]
        };
    }
}
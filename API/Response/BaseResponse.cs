namespace API.Response;

public sealed class BaseResponse<T>
{
    public T? Data { get; set; }
    public string? Message { get; set; }
    public bool Success { get; set; }

    public BaseResponse(Exception ex)
    {
        Success = false;
        Message = ex.Message;
    }
    
    public  BaseResponse(T data)
    {
        Success = true;
        Data = data;
        Message = string.Empty;
    }
}
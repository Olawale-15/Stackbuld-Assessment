namespace ProductManagement.Application.Response
{
    public class BaseResponse
    {
        public string Message { get; set; } = default!;
        public bool Status { get; set; }
    }

    public class BaseResponse<T> : BaseResponse
    {
        public T Data { get; set; } = default!;
    }
}

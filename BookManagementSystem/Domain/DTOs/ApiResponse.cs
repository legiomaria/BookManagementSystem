namespace BookManagementSystem.Domain.DTOs
{
    public class ApiResponse<T>
    {
        public bool Success { get; init; }

        public string Message { get; init; } = string.Empty;

        public T? Data { get; init; }

        public int StatusCode { get; init; }

        public List<string>? Error { get; init; }


        public static ApiResponse<T> SuccessResponse(T data, string message = "Request Completed Successfully", int statusCode = 200)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                Message = message,
                StatusCode = statusCode
            };
        }

        public static ApiResponse<T> FailResponse(string message, int statusCode = 400, List<string>? error = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = statusCode,
                Error = error
            };
        }
    }
}

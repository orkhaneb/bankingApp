using static System.Runtime.InteropServices.JavaScript.JSType;

namespace User.Models
{
    public class ApiResponse<T>
    {
        public string? Message { get; set; }
        public T? Result { get; set; }
        public int? ErrorCode { get; set; }

        public static ApiResponse<T> Ok(T data, string? message = null) =>
                    new ApiResponse<T> { Message = message, Result = data };

        public static ApiResponse<T> Fail(string message, int errorCode) =>
            new ApiResponse<T> { Message = message, ErrorCode = errorCode };
    }
}

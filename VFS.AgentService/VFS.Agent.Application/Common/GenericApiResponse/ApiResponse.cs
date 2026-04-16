using System.Text.Json.Serialization;

namespace VFS.Agent.Application.Common.GenericApiResponse
{
    public class ApiResponse<T>
    {
        public int StatusCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        public T Data { get; set; }

        public string Error { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<string> Errors { get; set; }

        //success response with data
        public ApiResponse(T data, int statusCode, string message)
        {
            StatusCode = statusCode; // OK
            IsSuccess = true;
            Message = message;
            Data = data;
        }
        //success response without data
        public ApiResponse(int statusCode, string message)
        {
            StatusCode = statusCode; // OK
            IsSuccess = true;
            Message = message;
        }

        public ApiResponse(int statusCode, string message, string error)
        {
            StatusCode = statusCode; // Failed
            IsSuccess = false;
            Message = message;
            Error = error;

        }
        public ApiResponse(int statusCode, string message, List<string> errors)
        {
            StatusCode = statusCode; // Failed
            IsSuccess = false;
            Message = message;
            Errors = errors;
        }
    }
}

    


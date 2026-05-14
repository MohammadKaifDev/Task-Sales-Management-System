namespace TaskSalesManagement.API.Common
{
    /// <summary>
    /// Generic API response wrapper used across all endpoints.
    /// Ensures consistent response format throughout the application.
    /// </summary>
    /// <typeparam name="T">The type of data being returned</typeparam>
    public class ApiResponse<T>
    {
        // Indicates whether the operation was successful
        public bool Success { get; set; }

        // Human-readable message (e.g., "Task created successfully")
        public string Message { get; set; } = string.Empty;

        // The actual data payload (null on failure)
        public T? Data { get; set; }

        // List of validation or error messages
        public List<string> Errors { get; set; } = new List<string>();

        // HTTP Status Code (200, 201, 400, 404, 500)
        public int StatusCode { get; set; }

        // ─────────────────────────────────────────────
        // STATIC FACTORY METHODS - Easy response creation
        // ─────────────────────────────────────────────

        /// <summary>Creates a successful response with data</summary>
        public static ApiResponse<T> SuccessResponse(T data, string message = "Operation successful", int statusCode = 200)
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data,
                StatusCode = statusCode
            };
        }

        /// <summary>Creates a failure response with error details</summary>
        public static ApiResponse<T> FailureResponse(string message, int statusCode = 400, List<string>? errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Message = message,
                StatusCode = statusCode,
                Errors = errors ?? new List<string>()
            };
        }
    }

    /// <summary>
    /// Non-generic version for responses that return no data body
    /// Example: DELETE operations
    /// </summary>
    public class ApiResponse : ApiResponse<object>
    {
        public static ApiResponse SuccessNoData(string message = "Operation successful", int statusCode = 200)
        {
            return new ApiResponse
            {
                Success = true,
                Message = message,
                StatusCode = statusCode
            };
        }
    }
}
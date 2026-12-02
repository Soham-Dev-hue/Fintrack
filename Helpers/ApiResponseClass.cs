namespace FinTrack.Api.Helpers
{
    public class ApiResponseClass<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; }
        public string Status { get; set; }

        public ApiResponseClass(bool success, T data, string status)
        {
            Success = success;
            Data = data;
            Status = status;
        }
    }
}
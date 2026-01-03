namespace ResolutionsApi.Models
{
    public class ErrorResponse
    {
        public string Error { get; set; } = "BadRequest";
        public string Message { get; set; } = "Validation failed.";
        public List<string> Details { get; set; } = new();
    }
}

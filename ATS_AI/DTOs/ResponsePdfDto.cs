namespace ATS_AI.DTOs
{
    public class ResponsePdfDto
    {
        public string Text { get; set; } = string.Empty;
        public int PageCount { get; set; }
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
    }
}

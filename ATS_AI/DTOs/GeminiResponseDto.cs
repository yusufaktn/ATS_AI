namespace ATS_AI.DTOs
{
    public class GeminiResponseDto
    {
        public int AI_Score { get; set; }
        public string AI_Feedback { get; set; } = string.Empty;
        public List<string> MissingSkills { get; set; } = new List<string>();
    }
}

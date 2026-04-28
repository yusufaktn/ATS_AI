using ATS_AI.DTOs;

namespace ATS_AI.Abstract
{
    public interface IGeminiService
    {
        public Task<GeminiResponseDto> AnalayzeAI(string filepath, string jobdescription, string jobtitle, List<string> requiredSkills);
    }
}

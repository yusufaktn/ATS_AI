namespace ATS_AI.DTOs
{
    public class CreateJobDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Department { get; set; }
        public List<int>? SelectedSkillIds { get; set; }
    }
}

 namespace ATS_AI.Models
{
    public class Job : BaseEntity
    {
        public int Id { get; set; }
        public int EmployerId { get; set; }
        public Employer Employer { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Department { get; set; }


        public List<JobSkill> JobSkills { get; set; } = new List<JobSkill>();



    }
}

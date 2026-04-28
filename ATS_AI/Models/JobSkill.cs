namespace ATS_AI.Models
{
    public class JobSkill : BaseEntity
    {
        public int Id { get; set; }
        public int EmployerId { get; set; }
        public Employer Employer { get; set; }
        public int SkillId { get; set; }
        public Skill Skill { get; set; }
        public int JobId { get; set; }
        public Job Jobs { get; set; }

    }
}

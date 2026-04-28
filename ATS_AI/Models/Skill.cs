namespace ATS_AI.Models
{
    public class Skill:BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? EmployerId { get; set; }
        public Employer Employer { get; set; }
        public string? Category { get; set; }
    }
}

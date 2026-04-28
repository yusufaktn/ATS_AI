namespace ATS_AI.Models
{
    public class CandidateSkill:BaseEntity
    {
        public int Id { get; set; }
        public int CandidateId { get; set; }
        public Candidate Candidate { get; set; }
        public int SkillId { get; set; }
        public Skill Skill{ get; set; }
        public string ExperinceLevel { get; set; }
    }
}

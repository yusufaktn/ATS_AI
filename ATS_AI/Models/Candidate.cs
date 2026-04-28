namespace ATS_AI.Models
{
    public class Candidate:BaseEntity
    {
        public int Id { get; set; }
        public int AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public string FullName { get; set; }
    
        public string Cv_Path { get; set; }
        public string Resume_Text { get; set; }


        public List<CandidateSkill> CandidateSkills { get; set; } = new List<CandidateSkill>();


    }
}

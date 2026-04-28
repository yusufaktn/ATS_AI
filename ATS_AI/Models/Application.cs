namespace ATS_AI.Models
{
    public class Application:BaseEntity
    {
        public int Id { get; set; }
        public decimal AI_Score { get; set; }
        public string AI_Feedback { get; set; }

        public Job Jobs  { get; set; } 
        public int JobId { get; set; }

        public Candidate Candidate { get; set; }
        public int CandidateId { get; set; }
    }
}

namespace ATS_AI.Models
{
    public class Employer:BaseEntity
    {
        public int Id { get; set; }
        public int AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public string CompanyName { get; set; }
        public string WebSite { get; set; }
        public string Industry { get; set; }


        public List<Job> Jobs { get; set; } = new List<Job>();


    }
}

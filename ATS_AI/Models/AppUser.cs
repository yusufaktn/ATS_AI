using ATS_AI.Abstract;
using ATS_AI.Models.Enum;
using Microsoft.AspNetCore.Identity;

namespace ATS_AI.Models
{
    public class AppUser : IdentityUser<int>, IBaseEntity
    {

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public UserType UserType { get; set; } 




        public DateTime CreateDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool Status { get; set; } = true;




        public void SoftDelete()
        {
            IsDeleted = true;
            Status = false;
            UpdatedDate = DateTime.Now;
        }

        public void Update()
        {
            UpdatedDate = DateTime.Now;
        }

        public Candidate? Candidate { get; set; }

    }
}


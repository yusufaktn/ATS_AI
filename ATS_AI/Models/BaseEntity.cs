using ATS_AI.Abstract;

namespace ATS_AI.Models
{
    public abstract class BaseEntity : IBaseEntity
    {
        public DateTime CreateDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool Status { get; set; } = true;


        public BaseEntity()
        {
            CreateDate = DateTime.Now;
            UpdatedDate = DateTime.Now;
        }

        public void Update()
        {
            UpdatedDate = DateTime.Now;
        }
        public void SoftDelete()
        {
            IsDeleted = true;
            Status = false;
            UpdatedDate = DateTime.Now;

        }


    }
}

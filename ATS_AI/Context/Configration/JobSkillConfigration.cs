using ATS_AI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATS_AI.Context.Configration
{
    public class JobSkillConfigration : IEntityTypeConfiguration<JobSkill>
    {
        public void Configure(EntityTypeBuilder<JobSkill> builder)
        {
            builder.ToTable("JobSkills");
            builder.HasKey(x => x.Id);
           

            builder.HasOne(x => x.Employer)
                   .WithMany()
                   .HasForeignKey(x => x.EmployerId)
                   .OnDelete(DeleteBehavior.NoAction);
             
            builder.HasOne(x => x.Skill)
                   .WithMany()
                   .HasForeignKey(x => x.SkillId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x=>x.Jobs)
                .WithMany(x=>x.JobSkills)
                .HasForeignKey(x=>x.JobId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}

using ATS_AI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATS_AI.Context.Configration
{
    public class CandidateSkillConfigration : IEntityTypeConfiguration<CandidateSkill>
    {
        public void Configure(EntityTypeBuilder<CandidateSkill> builder)
        {
            builder.ToTable("CandidateSkills");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ExperinceLevel).HasMaxLength(100);

            builder.HasOne(x => x.Candidate)
                   .WithMany(x => x.CandidateSkills)
                   .HasForeignKey(x => x.CandidateId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Skill)
                   .WithMany()
                   .HasForeignKey(x => x.SkillId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}

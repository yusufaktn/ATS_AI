using ATS_AI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATS_AI.Context.Configration
{
    public class CandidateConfigration : IEntityTypeConfiguration<Candidate>
    {
        public void Configure(EntityTypeBuilder<Candidate> builder)
        {
            builder.ToTable("Candidates");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.FullName).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Cv_Path).HasMaxLength(500);
            builder.Property(x => x.Resume_Text).HasColumnType("nvarchar(max)");

            builder.HasOne(x => x.AppUser)
                   .WithOne(x => x.Candidate)
                   .HasForeignKey<Candidate>(x => x.AppUserId);

            builder.HasMany(x => x.CandidateSkills)
                   .WithOne(x => x.Candidate)
                   .HasForeignKey(x => x.CandidateId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}

using ATS_AI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATS_AI.Context.Configration
{
    public class ApplicationConfigration : IEntityTypeConfiguration<Application>
    {
        public void Configure(EntityTypeBuilder<Application> builder)
        {
            builder.ToTable("Applications");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.AI_Score).HasColumnType("decimal(18,2)");
            builder.Property(x => x.AI_Feedback).HasColumnType("nvarchar(max)");

            builder.HasOne(x => x.Jobs)
                   .WithMany()
                   .HasForeignKey(x => x.JobId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.Candidate)
                   .WithMany()
                   .HasForeignKey(x => x.CandidateId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}

using ATS_AI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATS_AI.Context.Configration
{
    public class JobsConfigration : IEntityTypeConfiguration<Job>
    {
        public void Configure(EntityTypeBuilder<Job> builder)
        {
            builder.ToTable("Jobs");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(300);
            builder.Property(x => x.Description).HasColumnType("nvarchar(max)");

            builder.HasOne(x => x.Employer)
                   .WithMany(x => x.Jobs)
                   .HasForeignKey(x => x.EmployerId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}

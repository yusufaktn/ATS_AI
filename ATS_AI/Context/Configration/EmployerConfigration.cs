using ATS_AI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATS_AI.Context.Configration
{
    public class EmployerConfigration : IEntityTypeConfiguration<Employer>
    {
        public void Configure(EntityTypeBuilder<Employer> builder)
        {
            builder.ToTable("Employers");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CompanyName).IsRequired().HasMaxLength(300);
            builder.Property(x => x.WebSite).HasMaxLength(500);
            builder.Property(x => x.Industry).HasMaxLength(200);

            builder.HasOne(x => x.AppUser)
                   .WithMany()
                   .HasForeignKey(x => x.AppUserId);

            builder.HasMany(x => x.Jobs)
                   .WithOne(x => x.Employer)
                   .HasForeignKey(x => x.EmployerId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}

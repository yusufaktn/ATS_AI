using ATS_AI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATS_AI.Context.Configration
{
    public class SkillConfigration : IEntityTypeConfiguration<Skill>
    {
        public void Configure(EntityTypeBuilder<Skill> builder)
        {
            builder.ToTable("Skills");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Category).HasMaxLength(200);
            builder.HasIndex(x => x.Name).IsUnique();



            builder.HasOne(x=>x.Employer)
                .WithMany()
                .HasForeignKey(x=>x.EmployerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}

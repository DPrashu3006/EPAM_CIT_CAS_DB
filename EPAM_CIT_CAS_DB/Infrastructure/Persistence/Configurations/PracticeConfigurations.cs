using EPAM_CIT_CAS_DB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EPAM_CIT_CAS_DB.Infrastructure.Persistence.Configurations
{
    public class PracticeConfigurations : IEntityTypeConfiguration<Practice>
    {
        public void Configure(EntityTypeBuilder<Practice> builder)
        {
            builder.ToTable("Practices", "CoreAcademicService");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id).ValueGeneratedOnAdd();

            builder.Property(p => p.Name).IsRequired().HasMaxLength(50);

            builder.HasIndex(p => p.Name).IsUnique();

            builder.Property(p => p.Status).IsRequired();

            builder.Property(p => p.CreatedBy).IsRequired().HasMaxLength(100);

            builder.Property(p => p.CreatedOn).IsRequired().HasColumnType("datetime2(3)").HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(p => p.ModifiedBy).HasMaxLength(100);

            builder.Property(p => p.ModifiedOn).HasColumnType("datetime2(3)");
        }
    }
}

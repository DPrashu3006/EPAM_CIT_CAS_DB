using EPAM_CIT_CAS_DB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EPAM_CIT_CAS_DB.Infrastructure.Persistence.Configurations
{
    public class BatchConfigurations : IEntityTypeConfiguration<Batch>
    {
        public void Configure(EntityTypeBuilder<Batch> builder)
        {
            builder.ToTable("Batches", "CoreAcademicService");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Id).ValueGeneratedOnAdd();

            builder.Property(b => b.Name).IsRequired().HasMaxLength(50);

            builder.HasIndex(b => b.Name).IsUnique();

            builder.Property(b => b.StartDate).IsRequired().HasColumnType("datetime2(3)").HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(b => b.EndDate).HasColumnType("datetime2(3)");

            builder.Property(b => b.Status).IsRequired();

            builder.Property(b => b.CreatedBy).IsRequired().HasMaxLength(100);

            builder.Property(b => b.CreatedOn).IsRequired().HasColumnType("datetime2(3)").HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(b => b.ModifiedBy).HasMaxLength(100);

            builder.Property(b => b.ModifiedOn).HasColumnType("datetime2(3)");
        }
    }
}

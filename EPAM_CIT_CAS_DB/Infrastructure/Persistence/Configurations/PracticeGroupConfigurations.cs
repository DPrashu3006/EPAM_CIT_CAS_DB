using EPAM_CIT_CAS_DB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EPAM_CIT_CAS_DB.Infrastructure.Persistence.Configurations
{
    public class PracticeGroupConfigurations : IEntityTypeConfiguration<PracticeGroup>
    {
        public void Configure(EntityTypeBuilder<PracticeGroup> builder)
        {
            builder.ToTable("PracticeGroups", "CoreAcademicService");

            builder.HasKey(pg => pg.Id);

            builder.Property(pg => pg.Id).ValueGeneratedOnAdd();

            builder.Property(pg => pg.Name).IsRequired().HasMaxLength(50);

            builder.HasIndex(pg => pg.Name).IsUnique();

            builder.Property(pg => pg.PracticeId).IsRequired();

            builder.Property(pg => pg.BatchId).IsRequired();

            builder.Property(pg => pg.SMEId).IsRequired();

            builder.Property(pg => pg.Status).IsRequired();

            builder.Property(pg => pg.CreatedBy).IsRequired().HasMaxLength(100);

            builder.Property(pg => pg.CreatedOn).IsRequired().HasColumnType("datetime2(3)").HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(pg => pg.ModifiedBy).HasMaxLength(100);

            builder.Property(pg => pg.ModifiedOn).HasColumnType("datetime2(3)");

            builder.HasOne(pg => pg.SME).WithMany(sme => sme.PracticeGroups).HasForeignKey(sme => sme.SMEId).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pg => pg.Practice).WithMany(p => p.PracticeGroups).HasForeignKey(pg => pg.PracticeId).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(pg => pg.Batch).WithMany(b => b.PracticeGroups).HasForeignKey(pg => pg.BatchId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}

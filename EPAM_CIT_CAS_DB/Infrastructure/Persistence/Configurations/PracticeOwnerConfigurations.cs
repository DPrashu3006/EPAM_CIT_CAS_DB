using EPAM_CIT_CAS_DB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EPAM_CIT_CAS_DB.Infrastructure.Persistence.Configurations
{
    public class PracticeOwnerConfigurations : IEntityTypeConfiguration<PracticeOwner>
    {
        public void Configure(EntityTypeBuilder<PracticeOwner> builder)
        {
            builder.ToTable("PracticeOwners","CoreAcademicService");

            builder.HasKey(po => po.Id);

            builder.Property(po => po.Id).ValueGeneratedOnAdd();

            builder.Property(po => po.UserId).IsRequired();

            builder.Property(po => po.PracticeId).IsRequired();

            builder.HasIndex(po => po.UserId).IsUnique();

            builder.HasIndex(po => po.PracticeId).IsUnique();

            builder.Property(po => po.Status).IsRequired();

            builder.Property(po => po.CreatedBy).IsRequired().HasMaxLength(100);

            builder.Property(po => po.CreatedOn).IsRequired().HasColumnType("datetime2(3)").HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(po => po.ModifiedBy).HasMaxLength(100);

            builder.Property(po => po.ModifiedOn).HasColumnType("datetime2(3)");

            builder.HasOne(po => po.Practice).WithOne(p => p.PracticeOwner).HasForeignKey<PracticeOwner>(po => po.Id).OnDelete(DeleteBehavior.NoAction);
        }
    }
}

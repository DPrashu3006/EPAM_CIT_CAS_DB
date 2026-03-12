using EPAM_CIT_CAS_DB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EPAM_CIT_CAS_DB.Infrastructure.Persistence.Configurations
{
    public class SMEConfigurations : IEntityTypeConfiguration<SME>
    {
        public void Configure(EntityTypeBuilder<SME> builder)
        {
            builder.ToTable("SMEs", "CoreAcademicService");

            builder.HasKey(sme => sme.Id);

            builder.Property(sme => sme.Id).ValueGeneratedOnAdd();

            builder.Property(sme => sme.UserId).IsRequired();

            builder.Property(sme => sme.PracticeId).IsRequired();

            builder.HasIndex(sme => sme.UserId).IsUnique();

            builder.Property(sme => sme.Status).IsRequired();

            builder.Property(sme => sme.CreatedBy).IsRequired().HasMaxLength(100);

            builder.Property(sme => sme.CreatedOn).IsRequired().HasColumnType("datetime2(3)").HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(sme => sme.ModifiedBy).HasMaxLength(100);

            builder.Property(sme => sme.ModifiedOn).HasColumnType("datetime2(3)");

            builder.HasOne(sme => sme.Practice).WithMany(p => p.SMEs).HasForeignKey(sme => sme.PracticeId);
        }
    }
}

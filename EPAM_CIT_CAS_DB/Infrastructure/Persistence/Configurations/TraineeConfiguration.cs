using EPAM_CIT_CAS_DB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EPAM_CIT_CAS_DB.Infrastructure.Persistence.Configurations
{
    public class TraineeConfiguration : IEntityTypeConfiguration<Trainee>
    {
        public void Configure(EntityTypeBuilder<Trainee> builder)
        {
            builder.ToTable("Trainees", "CoreAcademicService");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id).ValueGeneratedOnAdd();

            builder.Property(t => t.PracticeGroupId).IsRequired();

            builder.Property(t => t.Status).IsRequired();

            builder.Property(t => t.CreatedBy).IsRequired().HasMaxLength(100);

            builder.Property(t => t.CreatedOn).IsRequired().HasColumnType("datetime2(3)").HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(t => t.ModifiedBy).HasMaxLength(100);

            builder.Property(t => t.ModifiedOn).HasColumnType("datetime2(3)");

            builder.HasOne(t => t.PracticeGroup).WithMany(pg => pg.Trainees).HasForeignKey(t => t.PracticeGroupId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}

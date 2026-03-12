using CIT_Authorization.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CIT_Authorization.Infrastructure.Persistence.Configurations
{
    public class RoleConfigurations : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles","Auth");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Id).ValueGeneratedOnAdd();

            builder.Property(r => r.RoleName).IsRequired().HasMaxLength(50);

            builder.HasIndex(r => r.RoleName).IsUnique();

            builder.Property(r => r.Status).IsRequired();

            builder.Property(r => r.CreatedBy).IsRequired().HasMaxLength(100);

            builder.Property(r => r.CreatedOn).IsRequired().HasColumnType("datetime2(3)").HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(r => r.ModifiedBy).HasMaxLength(100);

            builder.Property(r => r.ModifiedOn).HasColumnType("datetime2(3)");
        }
    }
}

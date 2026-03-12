using CIT_Authorization.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CIT_Authorization.Infrastructure.Persistence.Configurations
{
    public class UserRoleConfigurations : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.ToTable("UserRoles","Auth");

            builder.HasKey(ur => ur.Id);

            builder.Property(ur => ur.Id).ValueGeneratedOnAdd();

            builder.Property(ur => ur.UserId).IsRequired();

            builder.Property(ur => ur.RoleId).IsRequired();

            builder.HasIndex(ur => new { ur.UserId, ur.RoleId }).IsUnique();

            builder.Property(ur => ur.Status).IsRequired();

            builder.Property(u => u.CreatedBy).IsRequired().HasMaxLength(100);

            builder.Property(u => u.CreatedOn).IsRequired().HasColumnType("datetime2(3)").HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(u => u.ModifiedBy).HasMaxLength(100);

            builder.Property(u => u.ModifiedOn).HasColumnType("datetime2(3)");

            builder.HasOne(ur => ur.User).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.UserId).OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(ur => ur.Role).WithMany(r => r.UserRoles).HasForeignKey(ur => ur.RoleId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}

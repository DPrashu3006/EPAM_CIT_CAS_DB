using CIT_Authorization.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CIT_Authorization.Infrastructure.Persistence.Configurations
{
    public class UserConfigurations : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users","Auth");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id).ValueGeneratedOnAdd();

            builder.Property(u => u.EmployeeId).IsRequired().HasMaxLength(100);

            builder.HasIndex(u => u.EmployeeId).IsUnique();

            builder.Property(u => u.FirstName).IsRequired().HasMaxLength(50);

            builder.Property(u => u.MiddleName).HasMaxLength(50);

            builder.Property(u => u.LastName).IsRequired().HasMaxLength(50);

            builder.Property(u => u.Email).IsRequired().HasMaxLength(100);

            builder.HasIndex(u => u.Email).IsUnique();

            builder.Property(u => u.Contact).IsRequired().HasMaxLength(10);

            builder.HasIndex(u => u.Contact).IsUnique();

            builder.Property(u => u.Status).IsRequired();

            builder.Property(u => u.CreatedBy).IsRequired().HasMaxLength(100);

            builder.Property(u => u.CreatedOn).IsRequired().HasColumnType("datetime2(3)").HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(u => u.ModifiedBy).HasMaxLength(100);

            builder.Property(u => u.ModifiedOn).HasColumnType("datetime2(3)");
        }
    }
}

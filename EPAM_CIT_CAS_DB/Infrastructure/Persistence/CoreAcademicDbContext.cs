using EPAM_CIT_CAS_DB.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace EPAM_CIT_CAS_DB.Infrastructure.Persistence
{
    public class CoreAcademicDbContext :  DbContext
    {
        public CoreAcademicDbContext(DbContextOptions<CoreAcademicDbContext> options) : base(options)
        {
        }
        public DbSet<Batch> Batches { get; set; }
        public DbSet<Practice> Practices { get; set; }
        public DbSet<PracticeGroup> PracticeGroups { get; set; }
        public DbSet<PracticeOwner> PracticeOwners { get; set; }
        public DbSet<SME> SMEs { get; set; }
        public DbSet<Trainee> Trainees { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CoreAcademicDbContext).Assembly);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EPAM_CIT_CAS_DB.Infrastructure.Persistence
{
    public class CoreAcademicDbContextFactory : IDesignTimeDbContextFactory<CoreAcademicDbContext>
    {
        public CoreAcademicDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

            var optionsBuilder = new DbContextOptionsBuilder<CoreAcademicDbContext>();

            optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

            return new CoreAcademicDbContext(optionsBuilder.Options);
        }
    }
}

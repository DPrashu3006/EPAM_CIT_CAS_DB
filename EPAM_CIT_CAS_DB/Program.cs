using CIT_Authorization.Infrastructure.Persistence;
using EPAM_CIT_CAS_DB.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EPAM_CIT_CAS_DB
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<CoreAcademicDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddDbContext<AuthDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            app.Run();
        }
    }
}

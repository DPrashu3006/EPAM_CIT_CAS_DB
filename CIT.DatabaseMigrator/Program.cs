using CIT_Authorization.Infrastructure.Persistence;
using EPAM_CIT_CAS_DB.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var services = new ServiceCollection();

services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

services.AddDbContext<CoreAcademicDbContext>(options =>
    options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

var provider = services.BuildServiceProvider();

using var scope = provider.CreateScope();

var authDb = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
authDb.Database.Migrate();

var academicDb = scope.ServiceProvider.GetRequiredService<CoreAcademicDbContext>();
academicDb.Database.Migrate();

Console.WriteLine("All databases migrated successfully.");
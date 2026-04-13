using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BookManagementSystem.Infrastructure.Context
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            optionsBuilder.UseSqlServer(
              "Server=DESKTOP-7LHG1JG\\MSSQLSERVER01;Database=BookDb;Trusted_Connection=True;TrustServerCertificate=True"
          );

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}

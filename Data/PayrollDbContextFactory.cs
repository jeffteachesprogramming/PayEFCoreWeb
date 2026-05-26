using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PayEFCoreWeb.Data
{
    // Used by the EF Core CLI tools (dotnet ef migrations add / database update)
    public class PayrollDbContextFactory : IDesignTimeDbContextFactory<PayrollDbContext>
    {
        public PayrollDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<PayrollDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=PayrollDatabaseASP03b;" +
                "Trusted_Connection=True;TrustServerCertificate=True");

            return new PayrollDbContext(optionsBuilder.Options);
        }
    }
}

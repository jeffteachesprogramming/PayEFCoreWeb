using Microsoft.EntityFrameworkCore;
using PayEFCoreWeb.Models;

namespace PayEFCoreWeb.Data
{
    public class PayrollDbContext : DbContext
    {
        public PayrollDbContext() { }

        public PayrollDbContext(DbContextOptions<PayrollDbContext> options)
            : base(options) { }

        public DbSet<Employee>             Employees             { get; set; } = null!;
        public DbSet<HourlyEmployee>       HourlyEmployees       { get; set; } = null!;
        public DbSet<PieceWorkerEmployee>  PieceWorkerEmployees  { get; set; } = null!;
        public DbSet<CommissionEmployee>   CommissionEmployees   { get; set; } = null!;
        public DbSet<SalariedEmployee>     SalariedEmployees     { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Table-Per-Type (TPT) mapping
            modelBuilder.Entity<Employee>()            .ToTable("Employees");
            modelBuilder.Entity<HourlyEmployee>()      .ToTable("HourlyEmployees");
            modelBuilder.Entity<PieceWorkerEmployee>() .ToTable("PieceWorkerEmployees");
            modelBuilder.Entity<CommissionEmployee>()  .ToTable("CommissionEmployees");
            modelBuilder.Entity<SalariedEmployee>()    .ToTable("SalariedEmployees");

            // Ignore computed GrossPay
            modelBuilder.Entity<Employee>().Ignore(e => e.GrossPay);

            // Decimal precision
            modelBuilder.Entity<HourlyEmployee>()
                .Property(h => h.HoursWorked).HasPrecision(5, 2);
            modelBuilder.Entity<HourlyEmployee>()
                .Property(h => h.HourlyRate).HasPrecision(8, 2);

            modelBuilder.Entity<PieceWorkerEmployee>()
                .Property(p => p.PricePerPiece).HasPrecision(8, 2);

            modelBuilder.Entity<CommissionEmployee>()
                .Property(c => c.SalesAmount).HasPrecision(12, 2);
            modelBuilder.Entity<CommissionEmployee>()
                .Property(c => c.CommissionPercentage).HasPrecision(5, 4);

            modelBuilder.Entity<SalariedEmployee>()
                .Property(s => s.Salary).HasPrecision(12, 2);

            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges()
        {
            RoundDecimalProperties();
            return base.SaveChanges();
        }

        private void RoundDecimalProperties()
        {
            var fourPlaceProperties = new HashSet<string> { "CommissionPercentage" };

            foreach (var entry in ChangeTracker.Entries()
                     .Where(e => e.State == EntityState.Added ||
                                 e.State == EntityState.Modified))
            {
                foreach (var property in entry.Properties
                         .Where(p => p.Metadata.ClrType == typeof(decimal)))
                {
                    int places = fourPlaceProperties.Contains(property.Metadata.Name) ? 4 : 2;
                    decimal raw = (decimal)property.CurrentValue!;
                    string formatted = raw.ToString("F" + places);
                    property.CurrentValue = decimal.Parse(formatted);
                }
            }
        }
    }
}

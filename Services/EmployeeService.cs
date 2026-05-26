using Microsoft.EntityFrameworkCore;
using PayEFCoreWeb.Data;
using PayEFCoreWeb.Models;

namespace PayEFCoreWeb.Services
{
    public class EmployeeService
    {
        private readonly PayrollDbContext _context;

        public EmployeeService(PayrollDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // ── READ ─────────────────────────────────────────────────────────────
        public List<Employee> GetAllEmployees()
        {
            var all = new List<Employee>();
            all.AddRange(_context.HourlyEmployees      .AsNoTracking().ToList());
            all.AddRange(_context.PieceWorkerEmployees .AsNoTracking().ToList());
            all.AddRange(_context.CommissionEmployees  .AsNoTracking().ToList());
            all.AddRange(_context.SalariedEmployees    .AsNoTracking().ToList());

            all.Sort((x, y) =>
            {
                int cmp = string.Compare(x.LastName,  y.LastName,  StringComparison.OrdinalIgnoreCase);
                return cmp != 0 ? cmp
                     : string.Compare(x.FirstName, y.FirstName, StringComparison.OrdinalIgnoreCase);
            });

            return all;
        }

        // ── CREATE ───────────────────────────────────────────────────────────
        public void Add(Employee employee)
        {
            if (employee == null) throw new ArgumentNullException(nameof(employee));

            switch (employee)
            {
                case HourlyEmployee      h: _context.HourlyEmployees     .Add(h); break;
                case PieceWorkerEmployee p: _context.PieceWorkerEmployees.Add(p); break;
                case CommissionEmployee  c: _context.CommissionEmployees .Add(c); break;
                case SalariedEmployee    s: _context.SalariedEmployees   .Add(s); break;
                default: throw new InvalidOperationException("Unsupported employee type.");
            }

            _context.SaveChanges();
        }

        // ── UPDATE ───────────────────────────────────────────────────────────
        public void Update(Employee employee)
        {
            if (employee == null) throw new ArgumentNullException(nameof(employee));

            var existingEntry = _context.ChangeTracker.Entries()
                .FirstOrDefault(e => e.Entity is Employee emp && emp.Id == employee.Id);

            if (existingEntry != null)
                existingEntry.CurrentValues.SetValues(employee);
            else
                _context.Entry(employee).State = EntityState.Modified;

            _context.SaveChanges();
        }

        // ── DELETE ───────────────────────────────────────────────────────────
        public void Delete(int employeeId)
        {
            Employee? emp =
                (Employee?)_context.HourlyEmployees     .Find(employeeId) ??
                (Employee?)_context.PieceWorkerEmployees.Find(employeeId) ??
                (Employee?)_context.CommissionEmployees .Find(employeeId) ??
                (Employee?)_context.SalariedEmployees   .Find(employeeId);

            if (emp == null)
                throw new InvalidOperationException(
                    $"Employee with Id {employeeId} not found.");

            _context.Remove(emp);
            _context.SaveChanges();
        }

        // ── FACTORY HELPERS ──────────────────────────────────────────────────
        public HourlyEmployee CreateHourlyEmployee(
            string firstName, string lastName,
            decimal hoursWorked, decimal hourlyRate)
            => new HourlyEmployee
            {
                FirstName   = firstName,
                LastName    = lastName,
                HoursWorked = hoursWorked,
                HourlyRate  = hourlyRate
            };

        public PieceWorkerEmployee CreatePieceWorkerEmployee(
            string firstName, string lastName,
            int piecesMade, decimal pricePerPiece)
            => new PieceWorkerEmployee
            {
                FirstName    = firstName,
                LastName     = lastName,
                PiecesMade   = piecesMade,
                PricePerPiece = pricePerPiece
            };

        public CommissionEmployee CreateCommissionEmployee(
            string firstName, string lastName,
            decimal salesAmount, decimal commissionPercentage)
            => new CommissionEmployee
            {
                FirstName            = firstName,
                LastName             = lastName,
                SalesAmount          = salesAmount,
                CommissionPercentage = commissionPercentage
            };

        public SalariedEmployee CreateSalariedEmployee(
            string firstName, string lastName, decimal salary)
            => new SalariedEmployee
            {
                FirstName = firstName,
                LastName  = lastName,
                Salary    = salary
            };
    }
}

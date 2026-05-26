using System.ComponentModel.DataAnnotations;

namespace PayEFCoreWeb.ViewModels
{
    // ── Shared base ──────────────────────────────────────────────────────────
    public class EmployeeBaseViewModel
    {
        [Required(ErrorMessage = "First Name is required.")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Last Name is required.")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = "";
    }

    // ── Hourly ───────────────────────────────────────────────────────────────
    public class HourlyEmployeeViewModel : EmployeeBaseViewModel
    {
        [Required]
        [Range(typeof(decimal), "0", "84",
            ErrorMessage = "Hours Worked must be between 0 and 84.")]
        [Display(Name = "Hours Worked")]
        public decimal HoursWorked { get; set; }

        [Required]
        [Range(typeof(decimal), "0", "99.99",
            ErrorMessage = "Hourly Rate must be between 0 and 99.99.")]
        [Display(Name = "Hourly Rate")]
        public decimal HourlyRate { get; set; }
    }

    // ── PieceWorker ──────────────────────────────────────────────────────────
    public class PieceWorkerEmployeeViewModel : EmployeeBaseViewModel
    {
        [Required]
        [Range(0, 100, ErrorMessage = "Pieces Made must be between 0 and 100.")]
        [Display(Name = "Pieces Made")]
        public int PiecesMade { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "1.00",
            ErrorMessage = "Price Per Piece must be between 0.01 and 1.00.")]
        [Display(Name = "Price Per Piece")]
        public decimal PricePerPiece { get; set; }
    }

    // ── Commission ───────────────────────────────────────────────────────────
    public class CommissionEmployeeViewModel : EmployeeBaseViewModel
    {
        [Required]
        [Range(typeof(decimal), "0", "0.30",
            ErrorMessage = "Commission Percentage must be between 0 and 0.30.")]
        [Display(Name = "Commission Percentage")]
        public decimal CommissionPercentage { get; set; }

        [Required]
        [Range(typeof(decimal), "0", "100000",
            ErrorMessage = "Sales Amount must be between 0 and 100,000.")]
        [Display(Name = "Sales Amount")]
        public decimal SalesAmount { get; set; }
    }

    // ── Salaried ─────────────────────────────────────────────────────────────
    public class SalariedEmployeeViewModel : EmployeeBaseViewModel
    {
        [Required]
        [Range(typeof(decimal), "0", "100000",
            ErrorMessage = "Salary must be between 0 and 100,000.")]
        [Display(Name = "Weekly Salary")]
        public decimal Salary { get; set; }
    }

    // ── List row (read-only display in the grid) ─────────────────────────────
    public class EmployeeListRowViewModel
    {
        public int     Id        { get; set; }
        public string  FirstName { get; set; } = "";
        public string  LastName  { get; set; } = "";
        public string  Type      { get; set; } = "";
        public decimal GrossPay  { get; set; }
        public string  Details   { get; set; } = "";
    }
}

using System.ComponentModel.DataAnnotations.Schema;

namespace PayEFCoreWeb.Models
{
    // Base class must be abstract
    public abstract class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName  { get; set; } = "";

        // Computed property — ignored by EF
        [NotMapped]
        public decimal GrossPay => CalculateGrossPay();

        // Must be implemented in all derived classes
        public abstract decimal CalculateGrossPay();
    }
}

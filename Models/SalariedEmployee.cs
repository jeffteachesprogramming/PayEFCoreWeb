namespace PayEFCoreWeb.Models
{
    public class SalariedEmployee : Employee
    {
        public SalariedEmployee() { }

        public decimal Salary { get; set; }

        public override decimal CalculateGrossPay()
        {
            return Salary;
        }
    }
}

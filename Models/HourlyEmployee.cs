namespace PayEFCoreWeb.Models
{
    public class HourlyEmployee : Employee
    {
        public const decimal MAXNONOT = 40.00m;
        public const decimal OVERRATE = 1.50m;

        public HourlyEmployee() { }

        public decimal HoursWorked { get; set; }
        public decimal HourlyRate  { get; set; }

        public override decimal CalculateGrossPay()
        {
            if (HoursWorked <= MAXNONOT)
            {
                // Straight time
                return HoursWorked * HourlyRate;
            }
            else
            {
                // Overtime
                return MAXNONOT * HourlyRate +
                       ((HoursWorked - MAXNONOT) * HourlyRate * OVERRATE);
            }
        }
    }
}

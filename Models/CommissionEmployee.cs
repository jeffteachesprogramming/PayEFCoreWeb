namespace PayEFCoreWeb.Models
{
    public class CommissionEmployee : Employee
    {
        public CommissionEmployee() { }

        public decimal SalesAmount           { get; set; }
        public decimal CommissionPercentage  { get; set; }

        public override decimal CalculateGrossPay()
        {
            return CommissionPercentage * SalesAmount;
        }
    }
}

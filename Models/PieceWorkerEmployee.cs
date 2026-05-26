namespace PayEFCoreWeb.Models
{
    public class PieceWorkerEmployee : Employee
    {
        public PieceWorkerEmployee() { }

        public int     PiecesMade    { get; set; }
        public decimal PricePerPiece { get; set; }

        public override decimal CalculateGrossPay()
        {
            return PiecesMade * PricePerPiece;
        }
    }
}

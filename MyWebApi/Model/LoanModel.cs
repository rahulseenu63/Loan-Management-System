namespace MyWebApi.Models
{
public class LoanEntity
  {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string LoanType { get; set; } = string.Empty;
        public double LoanAmount { get; set; }
        public int TenureYears { get; set; }
        public double InterestRate { get; set; }
        public double EMI { get; set; }
        public DateTime ApplicationDate { get; set; }
        public string Status { get; set; } = string.Empty;

        public CustomerEntity Customer { get; set; }
  }
}
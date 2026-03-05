using System.Text.Json.Serialization;
namespace LoanMvcUI.Models
{
     public class AdminLoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class DashboardModel
    {
        public int TotalLoans { get; set; }
        public int HomeLoans { get; set; }
        public int VehicleLoans { get; set; }
        public int PersonalLoans { get; set; }
    }
    public class AdminLoanModel
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }

        public string LoanType { get; set; }
        public double LoanAmount { get; set; }
        public int TenureYears { get; set; }
        public double InterestRate { get; set; }
        public double Emi { get; set; }
        public DateTime ApplicationDate { get; set; }
        public string Status { get; set; }

    }
}

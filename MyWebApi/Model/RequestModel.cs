using System.ComponentModel.DataAnnotations;
namespace MyWebApi.Models
{
    public class LoanRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string CustomerName { get; set; }

        [Required]
        [Phone]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter valid 10-digit Indian mobile number")]
        public string PhoneNumber { get; set; }

        [Required]
        public string LoanType { get; set; }

        [Required]
        [Range(10000, 10000000, ErrorMessage = "Loan amount must be between 10,000 and 1 Crore")]
        public double LoanAmount { get; set; }

        [Required]
        [Range(1, 30, ErrorMessage = "Tenure must be between 1 and 30 years")]
        public int TenureYears { get; set; }

        [Required]
        [Range(21, 60, ErrorMessage = "Age must be between 21 and 60")]
        public int Age { get; set; }

        [Required]
        [Range(20000, 10000000, ErrorMessage = "Minimum income should be 20,000")]
        public double Income { get; set; }

        [Required]
        [Range(300, 900, ErrorMessage = "CIBIL score must be between 300 and 900")]
        public int Cibil { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        [StringLength(12)]
        public string AadharNumber { get; set; }
    }
}
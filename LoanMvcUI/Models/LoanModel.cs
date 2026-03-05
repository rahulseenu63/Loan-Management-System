using System.ComponentModel.DataAnnotations;

namespace LoanMvcUI.Models
{
    public class LoanModel
    {
        [Required(ErrorMessage = "Customer name is required")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        public string PhoneNumber { get; set; }

        [Required]
        public string LoanType { get; set; }

        [Required(ErrorMessage = "Loan amount is required")]
        public double LoanAmount { get; set; }

        [Required(ErrorMessage = "Tenure is required")]
        public int TenureYears { get; set; }

        [Required(ErrorMessage = "Age is required")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Income is required")]
        public double Income { get; set; }

        [Required(ErrorMessage = "CIBIL score is required")]
        public int Cibil { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; }

        [Required(ErrorMessage = "Aadhar number is required")]
        public string AadharNumber { get; set; }
    }
}
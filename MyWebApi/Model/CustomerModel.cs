using System.ComponentModel.DataAnnotations;
namespace MyWebApi.Models
{
    public class CustomerEntity
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int Age { get; set; }
        public double Income { get; set; }
        public int Cibil { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string AadharNumber { get; set; } = string.Empty;
        public ICollection<LoanEntity> Loans { get; set; } = new List<LoanEntity>();
}
}
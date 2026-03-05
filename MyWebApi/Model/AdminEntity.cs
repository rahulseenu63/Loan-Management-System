using System.ComponentModel.DataAnnotations;
namespace MyWebApi.Models
{
    public class AdminEntity
    {
        public int Id { get; set; }
        public string AdminName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
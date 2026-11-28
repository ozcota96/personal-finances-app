using core_api.Enums;
using System.ComponentModel.DataAnnotations;

namespace core_api.Models.Request
{
    public class CreateAccountDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public int Type { get; set; }
        public int StatementClosingDay { get; set; }
        public decimal CreditLimit { get; set; }
        public int PaymentDueDay { get; set; }
        public int UserId { get; set; }
    }
}

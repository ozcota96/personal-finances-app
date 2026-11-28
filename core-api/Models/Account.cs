using core_api.Enums;

namespace core_api.Models
{
    /// <summary>
    /// Account model will hold bank and credit card types.
    /// For bank accounts, the balance will be positive and represent the current amount of money.
    /// For credit cards, the balance will be positive and will represent the current amount to debt.
    /// </summary>
    public class Account
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public AccountTypes Type { get; set; }
        public int StatementClosingDay { get; set; }


        // Nullable credit card fields
        public decimal? CreditLimit { get; set; }
        public int? PaymentDueDay { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedBy { get; set; }

        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;
        public virtual IList<Movement> Movements { get; set; } = [];
    }
}

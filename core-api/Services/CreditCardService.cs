using core_api.Enums;
using core_api.Models;
using core_api.Repositories.Interfaces;
using core_api.Services.Interfaces;

namespace core_api.Services
{
    public class CreditCardService : ICardsService
    {
        private readonly IAccountsRepository _accountRepository;

        public AccountTypes AccountType => AccountTypes.CreditCard;


        public CreditCardService(IAccountsRepository accountsRepository)
        {
            _accountRepository = accountsRepository;
        }

        public async Task AddMovement(Account account, Movement movement)
        {
            account.Balance += GetBalanceDelta(movement);

            await _accountRepository.UpdateAccountAsync(account);
        }

        public decimal GetBalanceDelta(Movement movement)
        {
            return movement.Type == MovementTypes.Expense
                ? movement.Amount 
                : -movement.Amount;
        }
    }
}

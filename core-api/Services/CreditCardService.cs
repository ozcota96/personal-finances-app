using core_api.Enums;
using core_api.Models;
using core_api.Repositories.Interfaces;
using core_api.Services.Interfaces;

namespace core_api.Services
{
    public class CreditCardService : ICardsService
    {
        private readonly IAccountsRepository _accountRepository;

        public CreditCardService(IAccountsRepository accountsRepository)
        {
            _accountRepository = accountsRepository;
        }

        public async Task AddMovement(Account account, Movement movement)
        {
            if (movement.Type == MovementTypes.Expense)
            {
                account.Balance += movement.Amount;
            }
            else if (movement.Type == MovementTypes.Income)
            {
                account.Balance -= movement.Amount;
            }

            await _accountRepository.UpdateAccountAsync(account);
        }

        public Task UpdateMovement(Account account, Movement movement)
        {
            throw new NotImplementedException();
        }
    }
}

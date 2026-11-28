using core_api.Enums;
using core_api.Models;
using core_api.Repositories.Interfaces;
using core_api.Services.Interfaces;

namespace core_api.Services
{
    public class DebitCardService : ICardsService
    {
        private readonly IAccountsRepository _accountRepository;
        public DebitCardService(IAccountsRepository accountsRepository)
        {
            _accountRepository = accountsRepository;
        }

        public async Task AddMovement(Account account, Movement movement)
        {
            account.Balance += movement.Type == MovementTypes.Income
                ? movement.Amount
                : -movement.Amount;

            await _accountRepository.UpdateAccountAsync(account);
        }

        public Task UpdateMovement(Account account, Movement movement)
        {
            throw new NotImplementedException();
        }
    }
}

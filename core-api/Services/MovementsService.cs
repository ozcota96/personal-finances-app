using core_api.Enums;
using core_api.Models;
using core_api.Models.Request;
using core_api.Models.Response;
using core_api.Repositories.Interfaces;
using core_api.Services.Interfaces;

namespace core_api.Services
{
    public class MovementsService : IMovementsService
    {
        private readonly IMovementRepository _movementRepository;
        private readonly IAccountsRepository _accountRepository;
        private readonly IReadOnlyDictionary<AccountTypes, ICardsService> _cardsServices;

        public MovementsService(IMovementRepository movementRepository, 
            IAccountsRepository accountRepository,
            IEnumerable<ICardsService> cardsServices)
        {
            _movementRepository = movementRepository;
            _accountRepository = accountRepository;
            _cardsServices = cardsServices.ToDictionary(service => service.AccountType);
        }

        public async Task<IList<GetMovementDto>> GetDashboardMovements(int userId, int month, int year)
        {
            var movements = await _movementRepository.GetUserMovementsAsync(userId, month, year);
            return [.. movements.Select(m => new GetMovementDto
            {
                Id = m.Id,
                Amount = m.Amount,
                Description = m.Description,
                MovementType = m.Type,
                Date = m.Date,
                Account = m.Account?.Name ?? string.Empty,
                Category = m.Category?.Name ?? string.Empty,
                Subcategory = m.Subcategory?.Name ?? string.Empty
            })];
        }

        public async Task<Movement?> CreateMovement(CreateMovementDto movementDto)
        {
            var movement = new Movement
            {
                AccountId = movementDto.AccountId,
                Amount = movementDto.Amount,
                Description = movementDto.Description,
                CategoryId = movementDto.CategoryId,
                SubcategoryId = movementDto.SubcategoryId,
                Date = DateTime.SpecifyKind(movementDto.Date, DateTimeKind.Utc),
                Type = (MovementTypes)movementDto.Type,
                // History columns
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var account = await _accountRepository.GetAccountByIdAsync(movement.AccountId);
            if (account is null)
                return null;

            await GetCardService(account.Type).AddMovement(account, movement);

            return await _movementRepository.AddMovementAsync(movement);
        }

        public async Task<bool> UpdateMovement(int movementId, UpdateMovementDto movementDto, int userId)
        {
            var movement = await _movementRepository.GetMovementByIdAsync(movementId);

            if (movement?.Account is null)
                return false;

            if(movement.Account.UserId != userId)
                return false;

            var newAccount = await _accountRepository.GetAccountByIdAsync(movementDto.AccountId);

            if (newAccount is null || newAccount.UserId != userId)
                return false;

            var oldAccount = movement.Account;
            var oldDelta = GetCardService(oldAccount.Type).GetBalanceDelta(movement);

            var updatedMovement = new Movement
            {
                Id = movement.Id,
                AccountId = movementDto.AccountId,
                Amount = movementDto.Amount,
                Description = movementDto.Description,
                CategoryId = movementDto.CategoryId,
                SubcategoryId = movementDto.SubcategoryId,
                Date = DateTime.SpecifyKind(movementDto.Date, DateTimeKind.Utc),
                Type = (MovementTypes)movementDto.Type,
                // History columns
                CreatedAt = movement.CreatedAt,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = userId
            };

            var newDelta = GetCardService(newAccount.Type).GetBalanceDelta(updatedMovement);

            if (movementDto.AccountId == movement.AccountId)
            {
                oldAccount.Balance += newDelta - oldDelta;
            }
            else
            {
                oldAccount.Balance -= oldDelta;
                newAccount.Balance += newDelta;
            }

            await _accountRepository.UpdateAccountAsync(oldAccount);

            if (movementDto.AccountId != movement.AccountId)
            {
                await _accountRepository.UpdateAccountAsync(newAccount);
            }

            movement.AccountId = movementDto.AccountId;
            movement.Account = newAccount;
            movement.Amount = movementDto.Amount;
            movement.Type = updatedMovement.Type;
            movement.Description = movementDto.Description;
            movement.Date = updatedMovement.Date;
            movement.CategoryId = movementDto.CategoryId;
            movement.SubcategoryId = movementDto.SubcategoryId;
            // History columns
            movement.UpdatedAt = DateTime.UtcNow;
            movement.UpdatedBy = userId;

            await _movementRepository.UpdateMovementAsync(movement);

            return true;
        }

        public async Task<bool> DeleteMovement(int movementId, int userId)
        {
            var movement = await _movementRepository.GetMovementByIdAsync(movementId);
            if (movement is null)
                return false;

            var account = await _accountRepository.GetAccountByIdAsync(movement.AccountId);
            if (account is null)
                return false;

            account.Balance -= GetCardService(account.Type).GetBalanceDelta(movement);
            await _accountRepository.UpdateAccountAsync(account);

            movement.IsDeleted = true;
            // History columns
            movement.UpdatedAt = DateTime.UtcNow;
            movement.UpdatedBy = userId;

            await _movementRepository.DeleteMovementAsync(movement);
            return true;
        }

        private ICardsService GetCardService(AccountTypes accountType)
        {
            return _cardsServices.TryGetValue(accountType, out var service) ? 
                service 
                : throw new ArgumentOutOfRangeException(
                    nameof(accountType),
                    accountType,
                    "Unsupported account type.");
        }
    }
}
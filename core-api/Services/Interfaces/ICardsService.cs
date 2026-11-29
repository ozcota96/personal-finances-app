using core_api.Enums;
using core_api.Models;

namespace core_api.Services.Interfaces
{
    public interface ICardsService
    {
        AccountTypes AccountType { get; }
        Task AddMovement(Account account, Movement movement);
        decimal GetBalanceDelta(Movement movement);
    }
}

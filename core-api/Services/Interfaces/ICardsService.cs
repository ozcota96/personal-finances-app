using core_api.Models;

namespace core_api.Services.Interfaces
{
    public interface ICardsService
    {
        Task AddMovement(Account account, Movement movement);
        Task UpdateMovement(Account account, Movement movement);
    }
}

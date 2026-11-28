using core_api.Models;

namespace core_api.Services.Interfaces
{
    public interface ICreditCardService
    {
        Task NewMovementAdded(Account account, Movement movement);
    }
}

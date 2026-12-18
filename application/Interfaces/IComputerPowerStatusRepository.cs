using domain.Entities;

namespace application.Interfaces
{
    public interface IComputerPowerStatusRepository
    {
        Task<ComputerPowerStatus?> GetByNameAsync(string name);
    }
}

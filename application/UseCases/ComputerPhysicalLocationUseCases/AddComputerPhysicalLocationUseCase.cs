using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.ComputerPhysicalLocationUseCases
{
    public class AddComputerPhysicalLocationUseCase
    {
        private readonly IComputerPhysicalLocationRepository _computerPhysicalLocationRepository;

        public AddComputerPhysicalLocationUseCase(IComputerPhysicalLocationRepository computerPhysicalLocationRepository)
        {
            _computerPhysicalLocationRepository = computerPhysicalLocationRepository;
        }

        public async Task ExecuteAsync(ComputerPhysicalLocation computerPhysicalLocation)
        {
            // pre-contract
            if (computerPhysicalLocation is null)
                throw new ApplicationLayerException("O caso de uso de adicionar uma localização física recebeu null como parâmetro.");
            if (await AlreadyExists(computerPhysicalLocation))
                throw new DuplicateEntityException("Esta localização já existe.");

            await _computerPhysicalLocationRepository.AddAsync(computerPhysicalLocation);
        }

        public async Task<bool> AlreadyExists(ComputerPhysicalLocation computerPhysicalLocation)
        {
            return await _computerPhysicalLocationRepository.AlreadyExistsAsync(computerPhysicalLocation);
        }
    }
}

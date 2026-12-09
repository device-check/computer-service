using application.Exceptions;
using application.Interfaces;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.ComputerPhysicalLocationUseCases
{
    public class DeleteComputerPhysicalLocationUseCase
    {
        private readonly IComputerPhysicalLocationRepository _computerPhysicalLocationRepository;

        public DeleteComputerPhysicalLocationUseCase(IComputerPhysicalLocationRepository computerPhysicalLocationRepository)
        {
            _computerPhysicalLocationRepository = computerPhysicalLocationRepository;
        }

        public async Task ExecuteAsync(Guid id_computer_physical_location)
        {
            // pre-contract
            if (Guid.Empty == id_computer_physical_location)
                throw new ApplicationLayerException("O caso de uso de remover uma localização física recebeu um ID vazio.");
            if (await NotExistsAsync(id_computer_physical_location))
                throw new EntityNotFoundException("Esta localização física não foi encontrada para ser removida.");

            await _computerPhysicalLocationRepository.DeleteAsync(id_computer_physical_location);
        }

        public async Task<bool> NotExistsAsync(Guid id_computer_physical_location)
        {
            return !await _computerPhysicalLocationRepository.AlreadyExistsAsync(id_computer_physical_location);
        }
    }
}

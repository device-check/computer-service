using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.ComputerPhysicalLocationUseCases
{
    public class GetComputerPhysicalLocationUseCase
    {
        private readonly IComputerPhysicalLocationRepository _computerPhysicalLocationRepository;

        public GetComputerPhysicalLocationUseCase(IComputerPhysicalLocationRepository computerPhysicalLocationRepository)
        {
            _computerPhysicalLocationRepository = computerPhysicalLocationRepository;
        }

        public async Task<List<ComputerPhysicalLocation>> ExecuteAsync(int page, int pageSize)
        {
            // pre-contract
            if (page == 0 || page < 0)
                throw new InvalidInputException("Número da página deve ser maior que zero.");
            if (pageSize == 0 || pageSize < 0)
                throw new InvalidInputException("Tamanho da página deve ser maior que zero.");

            return await _computerPhysicalLocationRepository.GetAsync(page, pageSize);
        }

        public async Task<ComputerPhysicalLocation?> ExecuteAsync(Guid id)
        {
            // pre-contract
            if (id == Guid.Empty)
                throw new ApplicationLayerException("O caso de uso de buscar uma localização física por ID recebeu um ID vazio.");

            return await _computerPhysicalLocationRepository.GetByIdAsync(id);
        }
    }
}

using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.BuildingUseCases
{
    public class GetBuildingUseCase
    {
        private readonly IBuildingRepository _buildingRepository;

        public GetBuildingUseCase(IBuildingRepository buildingRepository)
        {
            _buildingRepository = buildingRepository;
        }

        public async Task<List<Building>> ExecuteAsync(int page, int pageSize)
        {
            // pre-contract
            if (page == 0 || page < 0)
                throw new InvalidInputException("Número da página deve ser maior que zero.");
            if (pageSize == 0 || pageSize < 0)
                throw new InvalidInputException("Tamanho da página deve ser maior que zero.");

            return await _buildingRepository.GetAsync(page, pageSize);
        }

        public async Task<Building?> ExecuteAsync(Guid id)
        {
            // pré-contract
            if (id == Guid.Empty)
                throw new ApplicationLayerException("O caso de uso de buscar um bloco por ID recebeu null como parâmetro.");

            return await _buildingRepository.GetByIdAsync(id);
        }
    }
}

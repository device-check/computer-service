using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using Microsoft.Win32.SafeHandles;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.BuildingUseCases
{
    public class AddBuildingUseCase
    {
        private readonly IBuildingRepository _buildingRepository;

        public AddBuildingUseCase(IBuildingRepository buildingUseCase)
        {
            _buildingRepository = buildingUseCase;
        }

        public async Task ExecuteAsync(Building building)
        {
            // pré-contract
            if (building is null)
                throw new ApplicationLayerException("O caso de uso de adição de um bloco recebeu null como parâmetro.");
            if (await AlreadyExistsAsync(building.GetName()))
                throw new DuplicateEntityException($"O bloco de nome: {building.GetName()} já existe.");

            await _buildingRepository.AddAsync(building);
        }

        public async Task<bool> AlreadyExistsAsync(string buildingName)
        {
            return await _buildingRepository.AlreadyExistsAsync(buildingName);
        }
    }
}

using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata.Ecma335;

namespace application.UseCases.BuildingUseCases
{
    public class DeleteBuildingUseCase
    {
        private IBuildingRepository _buildingRepository;

        public DeleteBuildingUseCase(IBuildingRepository buildingRepository)
        {
            _buildingRepository = buildingRepository;
        }

        public async Task ExecuteAsync(Building building)
        {
            // pré-contract
            if (building is null)
                throw new ApplicationLayerException("O caso de uso de remoção de um bloco recebeu null como parâmetro.");
            if (await NotExistsAsync(building.GetName()))
                throw new EntityNotFoundException("O bloco não foi encontrado para ser removido.");

            await _buildingRepository.DeleteAsync(building);
        }

        public async Task<bool> NotExistsAsync(string buildingName)
        {
            return !await _buildingRepository.AlreadyExistsAsync(buildingName);  
        }
    }
}

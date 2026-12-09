using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.BuildingUseCases
{
    public class UpdateBuildingUseCase
    {
        private readonly IBuildingRepository _buildingRepository;

        public UpdateBuildingUseCase(IBuildingRepository buildingRepository)
        {
            _buildingRepository = buildingRepository;
        }

        public async Task ExecuteAsync(Guid id, Building buildingModified)
        {
            //pre-contract
            if (Guid.Empty == id)
                throw new ApplicationLayerException("O caso de uso de atualizar um bloco recebeu um ID vazio.");
            if (buildingModified is null)
                throw new ApplicationLayerException("O caso de uso de atualizar um bloco recebeu null como parâmetro.");
            if (await NotExistsAsync(id))
                throw new EntityNotFoundException("Não foi encontrado este bloco para ser atualizado.");

            await _buildingRepository.UpdateAsync(id, buildingModified);
        }

        public async Task<bool> NotExistsAsync(Guid id)
        {
            return !await _buildingRepository.AlreadyExistsAsync(id);
        }
    }
}

using application.Exceptions;
using application.Interfaces;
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

        public async Task ExecuteAsync(Guid id, string? name)
        {
            //pre-contract
            if (Guid.Empty == id)
                throw new ApplicationLayerException("O caso de uso de atualizar um bloco recebeu um ID vazio.");
            if (name is null)
                throw new InvalidInputException("Não houve modificação para que aconteça uma atualização.");
            if (await NotExistsAsync(id))
                throw new EntityNotFoundException("Não foi encontrado este bloco para ser atualizado.");

            await _buildingRepository.UpdateAsync(
                id,
                name);
        }

        public async Task<bool> NotExistsAsync(Guid id)
        {
            return !await _buildingRepository.AlreadyExistsAsync(id);
        }
    }
}

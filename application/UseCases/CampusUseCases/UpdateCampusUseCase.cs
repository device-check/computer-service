using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.CampusUseCases
{
    public class UpdateCampusUseCase
    {
        private readonly ICampusRepository _campusRepository;

        public UpdateCampusUseCase(ICampusRepository campusRepository)
        {
            _campusRepository = campusRepository;
        }

        public async Task ExecuteAsync(Guid id, Campus campusModified)
        {
            //pre-contract
            if (Guid.Empty == id)
                throw new ApplicationLayerException("O caso de uso de atualizar um campus recebeu um ID vazio.");
            if (campusModified is null)
                throw new ApplicationLayerException("O caso de uso de atualizar um campus recebeu null como parâmetro.");
            if (await NotExistsAsync(id))
                throw new EntityNotFoundException("Este campus não foi encontrado para ser atualizado.");

            await _campusRepository.UpdateAsync(id, campusModified);
        }

        public async Task<bool> NotExistsAsync(Guid id)
        {
            return !await _campusRepository.AlreadyExistsAsync(id);
        }
    }
}

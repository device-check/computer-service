using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.CampusUseCases
{
    public class DeleteCampusUseCase
    {
        private readonly ICampusRepository _campusRepository;

        public DeleteCampusUseCase(ICampusRepository campusRepository)
        {
            _campusRepository = campusRepository;
        }

        public async Task ExecuteAsync(Campus campus)
        {
            // pré-contract
            if (campus is null)
                throw new ApplicationLayerException("O caso de uso de remoção de um campus recebeu null como parâmetro.");
            if (await NotExistsAsync(campus.GetName()))
                throw new EntityNotFoundException("Este campus não foi encontrado para ser removido.");

            await _campusRepository.DeleteAsync(campus);
        }

        public async Task<bool> NotExistsAsync(string campusName)
        {
            return !await _campusRepository.AlreadyExistsAsync(campusName);
        }
    }
}

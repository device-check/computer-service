using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.CampusUseCases
{
    public class AddCampusUseCase
    {
        private readonly ICampusRepository _campusRepository;

        public AddCampusUseCase(ICampusRepository campusRepository)
        {
            _campusRepository = campusRepository;
        }

        public async Task ExecuteAsync(Campus campus)
        {
            // Pré-contract
            if (campus is null)
                throw new ApplicationLayerException("O caso de uso de adição de um campus recebeu null como parâmetro.");
            if (await AlreadyExistsAsync(campus.GetName()))
                throw new DuplicateEntityException($"O campus com o nome: {campus.GetName()} já existe.");

            await _campusRepository.AddAsync(campus);
        }

        public async Task<bool> AlreadyExistsAsync(string campusName)
        {
            return await _campusRepository.AlreadyExistsAsync(campusName);
        }
    }
}
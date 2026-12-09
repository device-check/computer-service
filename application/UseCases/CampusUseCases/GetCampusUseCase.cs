using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.CampusUseCases
{
    public class GetCampusUseCase
    {
        private readonly ICampusRepository _campusRepository;

        public GetCampusUseCase(ICampusRepository campusRepository)
        {
            _campusRepository = campusRepository;
        }

        public async Task<List<Campus>> ExecuteAsync(int page, int pageSize)
        {
            // pre-contract
            if (page == 0 || page < 0)
                throw new InvalidInputException("Número da página deve ser maior que zero.");
            if (pageSize == 0 || pageSize < 0)
                throw new InvalidInputException("Tamanho da página deve ser maior que zero.");

            return await _campusRepository.GetAsync(page, pageSize);
        }

        public async Task<Campus?> ExecuteAsync(Guid id)
        {
            // pre-contract
            if (Guid.Empty == id)
                throw new ApplicationLayerException("O caso de uso de buscar um campus por ID recebeu um ID vazio.");

            return await _campusRepository.GetByIdAsync(id);
        }
    }
}

using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.ComputerTypeUseCases
{
    public class GetComputerTypeUseCase
    {
        private readonly IComputerTypeRepository _computerTypeRepository;

        public GetComputerTypeUseCase(IComputerTypeRepository computerTypeRepository)
        {
            _computerTypeRepository = computerTypeRepository;
        }

        public async Task<List<ComputerType>> ExecuteAsync(int page, int pageSize)
        {
            // pre-contract
            if (page == 0 || page < 0)
                throw new InvalidInputException("Número da página deve ser maior que zero.");
            if (pageSize == 0 || pageSize < 0)
                throw new InvalidInputException("Tamanho da página deve ser maior que zero.");

            return await _computerTypeRepository.GetAsync(page, pageSize);
        }

        public async Task<ComputerType> ExecuteAsync(string byName)
        {
            //pre-contract
            if (string.IsNullOrWhiteSpace(byName))
                throw new ApplicationLayerException("O caso de uso de obter um tipo de computador por nome recebeu null ou espaço em branco como parâmetro.");

            ComputerType? computerType = await _computerTypeRepository.GetByNameAsync(byName.ToUpper());
            if (computerType is null)
                throw new EntityNotFoundException($"Não existe nenhum nome de tipo de computador: {byName.ToUpper()}");

            return computerType;
        }
    }
}

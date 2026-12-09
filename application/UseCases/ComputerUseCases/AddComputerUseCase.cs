using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;
using System.Net.NetworkInformation;

namespace application.UseCases.ComputerUseCases
{
    public class AddComputerUseCase
    {
        private readonly IComputerRepository _computerRepository;

        public AddComputerUseCase(IComputerRepository computerRepository)
        {
            _computerRepository = computerRepository;
        }

        public async Task ExecuteAsync(Computer computer)
        {
            // Pré-contract
            if (computer is null)
                throw new ApplicationLayerException("O caso de uso de adição de um computador recebeu null como parâmetro.");
            if (await AlreadyExistsAsync(computer.GetMacAddress()))
                throw new DuplicateEntityException($"O computador com o endereço mac: {computer.GetMacAddress()} já existe.");

            await _computerRepository.AddAsync(computer);            
        }

        public async Task<bool> AlreadyExistsAsync(PhysicalAddress computerMacAddress)
        {
            return await _computerRepository.AlreadyExistsAsync(computerMacAddress);
        }
    }
}

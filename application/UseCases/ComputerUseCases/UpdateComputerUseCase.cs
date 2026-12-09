using application.Exceptions;
using application.Interfaces;
using shared_kernel.Exceptions.ApplicationLayerExceptions;
using System.Net;
using System.Net.NetworkInformation;

namespace application.UseCases.ComputerUseCases
{
    public class UpdateComputerUseCase
    {
        private readonly IComputerRepository _computerRepository;

        public UpdateComputerUseCase(IComputerRepository computerRepository)
        {
            _computerRepository = computerRepository;
        }

        public async Task ExecuteAsync(
            Guid id, 
            Guid? id_support, 
            Guid? id_computer_physical_location, 
            Guid? id_computer_type, 
            Guid? id_computer_power_status, 
            PhysicalAddress? computerMacAddress, 
            IPAddress? computerIpv4Address)
        {
            // pre-contract

            if (id == Guid.Empty)
                throw new ApplicationLayerException(
                    "O caso de uso de atualizar um computador recebeu um ID vazio.");

            if (
                id_support is null &&
                id_computer_physical_location is null &&
                id_computer_type is null &&
                id_computer_power_status is null &&
                computerMacAddress is null &&
                computerIpv4Address is null
            )
                throw new InvalidInputException(
                    "Pelo menos um campo deve ser preenchido.");

            if (await NotExistsAsync(id))
                throw new EntityNotFoundException("Este computador não foi encontrado para ser atualizado.");

            await _computerRepository.UpdateAsync(
                id,
                id_support,
                id_computer_physical_location,
                id_computer_type,
                id_computer_power_status,
                computerMacAddress,
                computerIpv4Address);

        }
        
        public async Task<bool> NotExistsAsync(Guid id_computer)
        {
            return !await _computerRepository.AlreadyExistsAsync(id_computer);
        }
    }
}

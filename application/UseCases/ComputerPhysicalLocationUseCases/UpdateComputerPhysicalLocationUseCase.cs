using application.Exceptions;
using application.Interfaces;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.ComputerPhysicalLocationUseCases
{
    public class UpdateComputerPhysicalLocationUseCase
    {
        private readonly IComputerPhysicalLocationRepository _computerPhysicalLocationRepository;

        public UpdateComputerPhysicalLocationUseCase(IComputerPhysicalLocationRepository computerPhysicalLocationRepository)
        {
            _computerPhysicalLocationRepository = computerPhysicalLocationRepository;
        }

        public async Task ExecuteAsync(
            Guid id, 
            Guid? id_campus, 
            Guid? id_building, 
            int? floorNumber, 
            Guid? id_room)
        {
            // pre-contract

            if (id == Guid.Empty)
                throw new ApplicationLayerException(
                    "O caso de uso de atualizar uma localização física recebeu um ID vazio.");

            if (
                id_campus is null &&
                id_building is null &&
                floorNumber is null &&
                id_room is null
            )
                throw new InvalidInputException(
                    "Pelo menos um dos campos devem ser preenchidos.");

            if (await NotExistsAsync(id))
                throw new EntityNotFoundException("Esta localização física não foi encontrada para ser atualizada.");

            await _computerPhysicalLocationRepository.UpdateAsync(id, id_campus, id_building, floorNumber, id_room);
        }

        public async Task<bool> NotExistsAsync(Guid id_computer_physical_location)
        {
            return !await _computerPhysicalLocationRepository.AlreadyExistsAsync(id_computer_physical_location);
        }
    }
}

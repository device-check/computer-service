using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.ComputerPhysicalLocationUseCases
{
    public class AddComputerPhysicalLocationUseCase
    {
        private readonly IComputerPhysicalLocationRepository _computerPhysicalLocationRepository;

        public AddComputerPhysicalLocationUseCase(IComputerPhysicalLocationRepository computerPhysicalLocationRepository)
        {
            _computerPhysicalLocationRepository = computerPhysicalLocationRepository;
        }

        public async Task ExecuteAsync(ComputerPhysicalLocation computerPhysicalLocation)
        {
            // pre-contract
            if (computerPhysicalLocation is null)
                throw new ApplicationLayerException("O caso de uso de adicionar uma localização física recebeu null como parâmetro.");
            if (await AlreadyExists(
                computerPhysicalLocation.GetCampus().GetId(),
                computerPhysicalLocation.GetBuilding().GetId(),
                computerPhysicalLocation.GetFloor(),
                computerPhysicalLocation.GetRoom().GetId()))
                throw new DuplicateEntityException("Esta localização já existe.");

            await _computerPhysicalLocationRepository.AddAsync(computerPhysicalLocation);
        }

        public async Task<bool> AlreadyExists(
            Guid id_campus,
            Guid id_building, 
            int floorNumber, 
            Guid id_room)
        {
            return await _computerPhysicalLocationRepository.AlreadyExistsAsync(id_campus, id_building, floorNumber, id_room);
        }
    }
}

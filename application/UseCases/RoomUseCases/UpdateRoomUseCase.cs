
using application.Exceptions;
using application.Interfaces;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.RoomUseCases
{
    public class UpdateRoomUseCase
    {
        private readonly IRoomRepository _roomRepository;

        public UpdateRoomUseCase(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task ExecuteAsync(Guid id, string? name)
        {
            //pre-contract
            if (Guid.Empty == id)
                throw new ApplicationLayerException("O caso de uso de atualizar uma sala recebeu um id vazio.");
            if (string.IsNullOrEmpty(name) || string.IsNullOrWhiteSpace(name))
                throw new InvalidInputException("Não houve alterações para que aconteça uma atualização.");
            if (await NotExistsAsync(id))
                throw new EntityNotFoundException("Esta sala não foi encontrada para ser atualizada.");

            await _roomRepository.UpdateAsync(
                id, 
                name);
        }

        public async Task<bool> NotExistsAsync(Guid id)
        {
            return !await _roomRepository.AlreadyExistsAsync(id);
        }
    }
}

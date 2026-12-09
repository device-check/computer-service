using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.RoomUseCases
{
    public class DeleteRoomUseCase
    {
        private readonly IRoomRepository _roomRepository;

        public DeleteRoomUseCase(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task ExecuteAsync(Room room)
        {
            // pre-contract
            if (room is null)
                throw new ApplicationLayerException("O caso de uso de remover uma sala recebeu null como parâmetro.");
            if (await NotExistsAsync(room.GetName()))
                throw new EntityNotFoundException("Esta sala não foi encontrada para ser removida.");

            await _roomRepository.DeleteAsync(room);
        }

        public async Task<bool> NotExistsAsync(string roomName)
        {
            return !await _roomRepository.AlreadyExistsAsync(roomName);
        }
    }
}

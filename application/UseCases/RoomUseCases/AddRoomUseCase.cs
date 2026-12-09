using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.RoomUseCases
{
    public class AddRoomUseCase
    {
        private readonly IRoomRepository _roomRepository;

        public AddRoomUseCase(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task ExecuteAsync(Room room)
        {
            // pré-contract
            if (room is null)
                throw new ApplicationLayerException("O caso de uso de adicionar uma sala recebeu null como parâmetro.");
            if (await AlreadyExistsAsync(room.GetName()))
                throw new DuplicateEntityException($"A sala com nome: {room.GetName()} já existe.");

            await _roomRepository.AddAsync(room);
        }

        public async Task<bool> AlreadyExistsAsync(string roomName)
        {
            return await _roomRepository.AlreadyExistsAsync(roomName);
        }
    }
}

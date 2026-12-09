using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.RoomUseCases
{
    public class GetRoomUseCase
    {
        private readonly IRoomRepository _roomRepository;

        public GetRoomUseCase(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task<List<Room>> ExecuteAsync(int page, int pageSize)
        {
            // pre-contract
            if (page == 0 || page < 0)
                throw new InvalidInputException("Número da página deve ser maior que zero.");
            if (pageSize == 0 || pageSize < 0)
                throw new InvalidInputException("Tamanho da página deve ser maior que zero.");

            return await _roomRepository.GetAsync(page, pageSize);
        }

        public async Task<Room?> ExecuteAsync(Guid id)
        {
            // pre-contract
            if (id == Guid.Empty)
                throw new ApplicationLayerException("O caso de uso de buscar sala por ID recebeu um ID vazio.");

            return await _roomRepository.GetByIdAsync(id);
        }
    }
}

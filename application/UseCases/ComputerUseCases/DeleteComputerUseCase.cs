using application.Exceptions;
using application.Interfaces;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace application.UseCases.ComputerUseCases
{
    public class DeleteComputerUseCase
    {
        private readonly IComputerRepository _computerRepository;

        public DeleteComputerUseCase(IComputerRepository computerRepository)
        {
            _computerRepository = computerRepository;
        }

        public async Task ExecuteAsync(Guid id_computer)
        {
            // Pré-contract            
            if (Guid.Empty == id_computer)
                throw new ApplicationLayerException("O caso de uso de remoção de um computador recebeu um ID vazio.");        
            if (await NotExistsAsync(id_computer))
                throw new EntityNotFoundException("Computador não encontrado para ser deletado.");

            await _computerRepository.DeleteAsync(id_computer);            
        } 

        public async Task<bool> NotExistsAsync(Guid id_computer)
        {
            return !await _computerRepository.AlreadyExistsAsync(id_computer);
        }
    }
}

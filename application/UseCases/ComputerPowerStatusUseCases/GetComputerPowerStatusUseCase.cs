using application.Exceptions;
using application.Interfaces;
using domain.Entities;
using shared_kernel.Exceptions.ApplicationLayerExceptions;

namespace interface_adapters.Controllers.v1
{
    public class GetComputerPowerStatusUseCase
    {
        private readonly IComputerPowerStatusRepository _computerPowerStatusRepository;

        public GetComputerPowerStatusUseCase(IComputerPowerStatusRepository computerPowerStatusRepository)
        {
            _computerPowerStatusRepository = computerPowerStatusRepository;
        }

        public async Task<ComputerPowerStatus> ExecuteAsync(string byName)
        {
            //pre-contract
            if (string.IsNullOrWhiteSpace(byName))
                throw new ApplicationLayerException("O caso de uso de obter um status de energia do computador por nome recebeu null ou espaço em branco como parâmetro.");

            ComputerPowerStatus computerPowerStatus = await _computerPowerStatusRepository.GetByNameAsync(byName.ToUpper());
            if (computerPowerStatus is null)
                throw new ApplicationLayerException("O caso de uso de obter um status de energia do computador recebeu no parâmetro um status que não existe.");

            return computerPowerStatus;
        }
    }
}
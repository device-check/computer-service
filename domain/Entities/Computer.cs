using domain.Exceptions;
using shared_kernel.Exceptions.DomainLayerExceptions;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace domain.Entities
{
    public class Computer
    {
        private Guid id_computer = Guid.NewGuid();
        private Guid id_computer_type;
        private Guid id_support;
        private Guid id_computer_physical_location;
        private Guid id_computer_power_status;
        private PhysicalAddress _computerMacAddress;
        private IPAddress _computerIpv4Address; 
        private ComputerPowerStatus _computerPowerStatus;
        private ComputerType _computerType;
        private ComputerPhysicalLocation _computerPhysicalLocation;

        private Computer()
        {
            // E.F Core
        }

        public Computer(
            Guid id_computer_type, 
            Guid id_support, 
            Guid id_computer_physical_location, 
            Guid id_computer_power_status,
            PhysicalAddress computerMacAddress,
            IPAddress computerIpv4Address)
        {
            SetIdSupport(id_support);
            SetIdComputerType(id_computer_type);
            SetIdComputerPhysicalLocation(id_computer_physical_location);
            SetIdComputerPowerStatus(id_computer_power_status);
            SetMacAddress(computerMacAddress);
            SetIpv4Address(computerIpv4Address);
        }

        public Guid GetId()
        {
            return id_computer;
        }

        public Guid GetIdSupport()
        {
            return id_support;
        }

        public ComputerType GetComputerType()
        {
            return _computerType;
        }

        public ComputerPhysicalLocation GetComputerPhysicalLocation()
        {
            return _computerPhysicalLocation;
        }

        public PhysicalAddress GetMacAddress()
        {
            return _computerMacAddress;
        }

        public IPAddress GetIpv4Address()
        {
            return _computerIpv4Address;
        }

        public ComputerPowerStatus GetPowerStatus()
        {
            return _computerPowerStatus;
        }

        private void SetIdComputerType(Guid idComputerType)
        {
            // Pré-contract
            if (Guid.Empty == idComputerType)                
                throw new BusinessRuleViolationException("O ID do tipo do computador está vazio.");

            id_computer_type = idComputerType;
        }

        private void SetIdSupport(Guid idSupport)
        {
            // Pré-contract
            if (Guid.Empty == idSupport)                
                throw new BusinessRuleViolationException("O ID do suporte está vazio.");

            id_support = idSupport;
        }

        public void SetIdComputerPhysicalLocation(Guid idComputerPhysicalLocation)
        {
            // Pré-contract
            if (Guid.Empty == idComputerPhysicalLocation)                
                throw new BusinessRuleViolationException("O ID da localização física do computador está vazio.");

            id_computer_physical_location = idComputerPhysicalLocation;
        }


        public void SetIpv4Address(IPAddress ipAddress)
        {
            // Pré-contract
            if (ipAddress is null)
                throw new BusinessRuleViolationException("Endereço IP não pode ser nulo.");
            if (ipAddress.AddressFamily != AddressFamily.InterNetwork)
                throw new BusinessRuleViolationException("O endereço IP deve ser do tipo IPV4.");
            if (IPAddress.IsLoopback(ipAddress))
                throw new BusinessRuleViolationException("O endereço IP é loopback.");
            if (ipAddress.Equals(IPAddress.Any))
                throw new BusinessRuleViolationException("O endereço IP não pode ser 0.0.0.0");

            _computerIpv4Address = ipAddress;
        }

        public void SetMacAddress(PhysicalAddress physicalAddress)
        {
            // Pré-contract
            if (physicalAddress is null)
                throw new BusinessRuleViolationException("Endereço mac não pode ser nulo.");

            if (physicalAddress.GetAddressBytes().Length != 6)
                throw new BusinessRuleViolationException("Endereço mac deve ter tamanho de 6 bytes.");

            _computerMacAddress = physicalAddress;
        }

        public void SetIdComputerPowerStatus(Guid id_computer_power_status)
        {
            // Pré-contract
            if (Guid.Empty == id_computer_power_status)
                throw new BusinessRuleViolationException("ID do status de energia do computador está vazio.");

            this.id_computer_power_status = id_computer_power_status;
        }

        public void ApplyUpdate(
            Guid? id_computer_type=null, 
            Guid? id_support=null,
            Guid? id_computer_physical_location=null,
            Guid? id_computer_power_status=null,
            PhysicalAddress? computerMacAddress= null,
            IPAddress? computerIpv4Address = null)
        {
            if (id_computer_type is not null)
                SetIdComputerType(id_computer_type.Value);

            if (id_support is not null)
                SetIdSupport(id_support.Value);

            if (id_computer_physical_location is not null)
                SetIdComputerPhysicalLocation(id_computer_physical_location.Value);

            if (id_computer_power_status is not null)
                SetIdComputerPowerStatus(id_computer_power_status.Value);

            if (computerMacAddress is not null)
                SetMacAddress(computerMacAddress);

            if (computerIpv4Address is not null)
                SetIpv4Address(computerIpv4Address);
        }
    }
}

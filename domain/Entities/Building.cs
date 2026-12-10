using domain.Exceptions;
using shared_kernel.Exceptions.DomainLayerExceptions;
using System.Net;
using System.Net.NetworkInformation;

namespace domain.Entities
{
    public class Building
    {
        private Guid id_building = Guid.NewGuid();
        private string _buildingName;

        private Building()
        {
            // E.F Core
        }

        public Building(string buildingName)
        {
            SetName(buildingName);
        }

        public Guid GetId()
        {
            return id_building;
        }

        public string GetName()
        {
            return _buildingName;
        }

        public void SetName(string buildingName)
        {
            // Pré-Contract
            if (string.IsNullOrEmpty(buildingName))
                throw new BusinessRuleViolationException("Nome do bloco não pode ser vázio ou nulo.");

            // Domain constraint
            string buildingNameUpperCase = buildingName.Trim().ToUpper();

            _buildingName = buildingNameUpperCase;
        }

        public void ApplyUpdate(string? name)            
        {
            if (name is not null)
                SetName(name);            
        }
    }
}
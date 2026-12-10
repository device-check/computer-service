using domain.Exceptions;
using shared_kernel.Exceptions.DomainLayerExceptions;
using System.Net;
using System.Net.NetworkInformation;

namespace domain.Entities
{
    public class Room
    {
        private Guid id_room = Guid.NewGuid();
        private string _roomName;

        private Room()
        {
            // E.F Core
        }
        public Room(string roomName)
        {
            SetName(roomName);
        }

        public Guid GetId()
        {
            return id_room;
        }

        public string GetName()
        {
            return _roomName;
        }

        public void SetName(string roomName)
        {
            // Pré-contract
            if (string.IsNullOrEmpty(roomName))
                throw new BusinessRuleViolationException("Nome da sala não pode ser vazio ou nulo.");

            // Domain constraint
            string roomNameUpperCase = roomName.Trim().ToUpper();

            _roomName = roomNameUpperCase;
        }

        public void ApplyUpdate(string? name)    
        {
            if (name is not null)
                SetName(name);            
        }
    }
}
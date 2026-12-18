using domain.Exceptions;
using shared_kernel.Exceptions.DomainLayerExceptions;

namespace domain.Entities
{
    public class ComputerPhysicalLocation
    {
        private Guid id_computer_physical_location = Guid.NewGuid();
        private Guid id_campus;
        private Guid id_building;
        private int _floorNumber;
        private Guid id_room;

        private Campus? _campus;
        private Building? _building;
        private Room? _room;

        private ComputerPhysicalLocation()
        {
            // E.F Core
        }      

        public ComputerPhysicalLocation(Guid idCampus, Guid idBuilding, int floorNumber, Guid idRoom)
        {
            SetIdCampus(idCampus);
            SetIdBuilding(idBuilding);
            _floorNumber = floorNumber;
            SetIdRoom(idRoom);
        }

        public Guid GetId()
        {
            return id_computer_physical_location;
        }

        public Campus GetCampus()
        {
            return _campus;
        }

        public Building GetBuilding()
        {
            return _building;
        }

        public int GetFloor()
        {
            return _floorNumber;
        }

        public Room GetRoom()
        {
            return _room;
        }
        private void SetIdCampus(Guid idCampus)
        {
            // Pré-contract
            if (Guid.Empty == idCampus)
                throw new BusinessRuleViolationException("ID do campus está vazio.");

            id_campus = idCampus;
        }

        private void SetIdBuilding(Guid idBuilding)
        {
            // Pré-contract
            if (Guid.Empty == idBuilding)
                throw new BusinessRuleViolationException("ID do bloco está vazio.");

            id_building = idBuilding;
        }

        private void SetIdRoom(Guid idRoom)
        {
            // Pré-contract
            if (Guid.Empty == idRoom)
                throw new BusinessRuleViolationException("ID da sala está vazio.");

            id_room = idRoom;
        }

        public void ApplyUpdate(Guid? id_campus, Guid? id_building, int? floorNumber, Guid? id_room)
        {
            if (id_campus is not null)
                SetIdCampus(id_campus.Value);

            if (id_building is not null)
                SetIdBuilding(id_building.Value);

            if (floorNumber is not null)
                _floorNumber = floorNumber.Value;

            if (id_room is not null)
                SetIdRoom(id_room.Value);
        }

        public override bool Equals(object? unknown)
        {
            if (unknown is not ComputerPhysicalLocation obj)
                return false;

            return
                obj.id_campus == this.id_campus &&
                obj.id_building == this.id_building &&
                obj._floorNumber == this._floorNumber &&
                obj.id_room == this.id_room;
        }
    }
}
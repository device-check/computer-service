using application.Interfaces;
using domain.Entities;
using infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using shared_kernel.Exceptions.InfrastructureLayerExceptions;

namespace infrastructure.Repositories
{
    public class ComputerPhysicalLocationRepository : IComputerPhysicalLocationRepository
    {
        private readonly ComputerDbContext _context;

        public ComputerPhysicalLocationRepository(ComputerDbContext computerDbContext)
        {
            _context = computerDbContext;
        }

        public async Task AddAsync(
            ComputerPhysicalLocation computerPhysicalLocation)
        {
            if (computerPhysicalLocation is null)
                throw new InfrastructureLayerException("Cannot add a null computer physical location.");

            await _context.ComputerPhysicalLocation
                .AddAsync(computerPhysicalLocation);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> AlreadyExistsAsync(Guid id_campus, Guid id_building, int floorNumber, Guid id_room)
        {
            return await _context.Campus
                .AnyAsync(c =>                
                    EF.Property<Guid>(c, "id_campus") == id_campus &&
                    EF.Property<Guid>(c, "id_building") == id_building &&
                    EF.Property<int>(c, "_floorNumber") == floorNumber &&
                    EF.Property<Guid>(c, "id_room") == id_room
                );
        }

        public async Task<bool> AlreadyExistsAsync(Guid id_computer_physical_location)
        {
            return await _context.ComputerPhysicalLocation
                .AnyAsync(c => EF.Property<Guid>(c, "id_computer_physical_location") == id_computer_physical_location);
        }

        public async Task<int> CountAsync()
        {
            return await _context.ComputerPhysicalLocation
                .CountAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var computerPhysicalLocation = await _context.ComputerPhysicalLocation
                .FirstOrDefaultAsync(c => EF.Property<Guid>(c, "id_computer_physical_location") == id);

            if (computerPhysicalLocation is null)
                throw new InfrastructureLayerException("Cannot delete a nonexistent computer physical location");

            _context.Remove<ComputerPhysicalLocation>(computerPhysicalLocation);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ComputerPhysicalLocation>> GetAsync(
            int page,
            int pageSize)
        {
            if (page < 1)
                throw new InfrastructureLayerException("Page number must be bigger 0.");

            if (pageSize < 1)
                throw new InfrastructureLayerException("Page size must be bigger 0.");

            return await _context.ComputerPhysicalLocation
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include("_campus")
                .Include("_building")
                .Include("_room")
                .ToListAsync();
        }

        public async Task<ComputerPhysicalLocation?> GetByIdAsync(Guid id)
        {
            return await _context.ComputerPhysicalLocation
                .AsNoTracking()
                .Include("_campus")
                .Include("_building")
                .Include("_room")
                .FirstOrDefaultAsync(c => EF.Property<Guid>(c, "id_computer_physical_location") == id);
        }

        public async Task UpdateAsync(
            Guid id, 
            Guid? id_campus,
            Guid? id_building, 
            int? floorNumber, 
            Guid? id_room)
        {
            var oldComputerPhysicalLocation = await _context.ComputerPhysicalLocation
                .FirstOrDefaultAsync(c => EF.Property<Guid>(c, "id_computer_physical_location") == id);

            if (oldComputerPhysicalLocation is null)
                throw new InfrastructureLayerException("Cannot update a nonexistent computer physical location.");

            oldComputerPhysicalLocation.ApplyUpdate(id_campus, id_building, floorNumber, id_room);

            await _context.SaveChangesAsync();
        }
    }
}
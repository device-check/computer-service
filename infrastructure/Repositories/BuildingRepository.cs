using application.Interfaces;
using domain.Entities;
using infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using shared_kernel.Exceptions.InfrastructureLayerExceptions;

namespace infrastructure.Repositories
{
    public class BuildingRepository : IBuildingRepository
    {
        private readonly ComputerDbContext _context;

        public BuildingRepository(ComputerDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Building building)
        {            
            await _context.Building.AddAsync(building);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AlreadyExistsAsync(string buildingName)
        {
            return await _context.Building
                .AnyAsync(b => EF.Property<string>(b, "_buildingName") == buildingName);
        }

        public async Task<bool> AlreadyExistsAsync(Guid id)
        {
            return await _context.Building
                .AnyAsync(b => EF.Property<Guid>(b, "id_building") == id);
        }

        public async Task<int> CountAsync()
        {
            return await _context.Building.CountAsync();
        }

        public async Task DeleteAsync(Building building)
        {          
            _context.Building.Remove(building);
            await _context.SaveChangesAsync();
        }

        public Task<List<Building>> GetAsync(int page, int pageSize)
        {
            return _context.Building
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<Building?> GetByIdAsync(Guid id)
        {
            return await _context.Building
                .AsNoTracking()
                .FirstOrDefaultAsync(c => EF.Property<Guid>(c, "id_building") == id);
        }

        public async Task UpdateAsync(Guid id, Building buildingModified)
        {
            var oldBuilding = await _context.Building
                .FirstOrDefaultAsync(b => EF.Property<Guid>(b, "id_building") == id);

            //pre-contract
            if (oldBuilding is null)
                throw new InfrastructureLayerException("Cannot update a nonexistent building.");

            oldBuilding.SetName(buildingModified.GetName());
            
            await _context.SaveChangesAsync();
        }
    }
}

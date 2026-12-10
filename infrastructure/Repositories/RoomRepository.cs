using application.Interfaces;
using domain.Entities;
using infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using shared_kernel.Exceptions.InfrastructureLayerExceptions;

namespace infrastructure.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private readonly ComputerDbContext _context;

        public RoomRepository(ComputerDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Room room)
        {
            // pre-contract
            if (room is null)
                throw new InfrastructureLayerException("Cannot add a null room");

            await _context.Room.AddAsync(room);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AlreadyExistsAsync(string roomName)
        {
            return await _context.Room
                .AnyAsync(r => EF.Property<string>(r, "_roomName") == roomName);
        }

        public async Task<bool> AlreadyExistsAsync(Guid id)
        {
            return await _context.Room
                .AnyAsync(r => EF.Property<Guid>(r, "id_room") == id);
        }

        public async Task<int> CountAsync()
        {
            return await _context.Room.CountAsync();
        }

        public async Task DeleteAsync(Room room)
        {
            // pre-contract
            if (room is null)
                throw new InfrastructureLayerException("Cannot delete a null room");

            _context.Room.Remove(room);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Room>> GetAsync(int page, int pageSize)
        {
            var room = await _context.Room
                .AsNoTracking()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return room;
        }

        public async Task<Room?> GetByIdAsync(Guid id)
        {
            return await _context.Room
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => EF.Property<Guid>(c, "id_campus") == id);
        }

        public async Task UpdateAsync(Guid id, string? name)
        {
            var oldRoom = await _context.Room
                .FirstAsync(r => EF.Property<Guid>(r, "id_room") == id);

            oldRoom.ApplyUpdate(name);
            await _context.SaveChangesAsync();
        }
    }
}

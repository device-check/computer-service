using application.Interfaces;
using domain.Entities;
using infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using shared_kernel.Exceptions.InfrastructureLayerExceptions;
using System.Net;
using System.Net.NetworkInformation;

namespace infrastructure.Repositories
{
    public class ComputerRepository : IComputerRepository
    {

        private readonly ComputerDbContext _context;

        public ComputerRepository(ComputerDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Computer computer)
        {
            // Pré-contract
            if (computer is null)
                throw new InfrastructureLayerException("Computer cannot be null to be added.");

            await _context.Computer.AddAsync(computer);
            await _context.SaveChangesAsync();
        }

        public async Task<int> CountAsync()
        {
            return await _context.Computer.CountAsync(); 
        }

        public async Task DeleteAsync(Guid id_computer)
        {
            var computer = _context.Computer
                .First(c => EF.Property<Guid>(c, "id_computer") == id_computer);

            _context.Computer.Remove(computer);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AlreadyExistsAsync(PhysicalAddress computerMacAddress)
        {           
            return await _context.Computer
                .AnyAsync(c => EF.Property<PhysicalAddress>(c, "_computerMacAddress") == computerMacAddress);            
        }

        public Task<List<Computer>> GetAsync(int page, int pageSize)
        {
            // Pré-contract
            if (page <= 0)
                throw new InfrastructureLayerException("Page must be greater than zero.");
            if (pageSize <= 0)
                throw new InfrastructureLayerException("Page size must be greater than zero.");

            var computers = _context.Computer
                .AsNoTracking()                
                .Skip((page - 1) * pageSize)
                .Take(pageSize)                    
                .Include("_computerPowerStatus")
                .Include("_computerType")
                .Include("_computerPhysicalLocation")
                .Include("_computerPhysicalLocation._campus")
                .Include("_computerPhysicalLocation._building")
                .Include("_computerPhysicalLocation._room")
                .ToListAsync();

            return computers;
        }

        public async Task<Computer?> GetByIdAsync(Guid id_computer)
        {
            // Pré-contract
            if (Guid.Empty == id_computer)
                throw new InfrastructureLayerException("Id computer must be valid.");

            var computer = await _context.Computer                
                .Include("_computerPowerStatus")
                .Include("_computerType")
                .Include("_computerPhysicalLocation")
                .Include("_computerPhysicalLocation._campus")
                .Include("_computerPhysicalLocation._building")
                .Include("_computerPhysicalLocation._room")
                .FirstOrDefaultAsync(c => EF.Property<Guid>(c, "id_computer") == id_computer);

            return computer;            
        }        

        public async Task UpdateAsync(
            Guid id, 
            Guid? id_support,
            Guid? id_computer_physical_location,
            Guid? id_computer_type, 
            Guid? id_computer_power_status, 
            PhysicalAddress? computerMacAddress, 
            IPAddress? computerIpv4Address)
        {
            var oldComputer = await _context.Computer
                .FirstOrDefaultAsync(c => EF.Property<Guid>(c, "id_computer") == id);

            if (oldComputer is null)
                throw new InfrastructureLayerException("Cannot update a nonexistent computer");

            oldComputer.ApplyUpdate(
                id_computer_type: id_computer_type,
                id_support: id_support,
                id_computer_physical_location: id_computer_physical_location,
                id_computer_power_status: id_computer_power_status,
                computerMacAddress: computerMacAddress,
                computerIpv4Address: computerIpv4Address);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> AlreadyExistsAsync(Guid id_computer)
        {
            return await _context.Computer
                .AnyAsync(c => EF.Property<Guid>(c, "id_computer") == id_computer);
        }

        public async Task<bool> AlreadyExistsAsync(IPAddress computerIpv4Address)
        {
            return await _context.Computer
                .AnyAsync(c => EF.Property<IPAddress>(c, "_computerIpv4Address") == computerIpv4Address);
        }
    }
}

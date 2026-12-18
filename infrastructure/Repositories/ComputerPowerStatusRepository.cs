using application.Interfaces;
using domain.Entities;
using infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace infrastructure.Repositories
{
    public class ComputerPowerStatusRepository : IComputerPowerStatusRepository
    {
        private readonly ComputerDbContext _context;

        public ComputerPowerStatusRepository(ComputerDbContext context)
        {
            _context = context;
        }

        public async Task<ComputerPowerStatus?> GetByNameAsync(string name)
        {
            return await _context.ComputerPowerStatus.FirstOrDefaultAsync(cps => EF.Property<string>(cps, "_statusName") == name);
        }
    }
}

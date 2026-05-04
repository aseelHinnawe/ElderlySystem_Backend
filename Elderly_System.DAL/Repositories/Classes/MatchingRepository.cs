using Elderly_System.DAL.Model;
using Elderly_System.DAL.Repositories.Interfaces;
using ElderlySystem.DAL.Data;
using ElderlySystem.DAL.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elderly_System.DAL.Repositories.Classes
{
    public class MatchingRepository : IMatchingRepository
    {
        private readonly ApplicationDbContext _context;

        public MatchingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Doctor>> GetDoctorsForMatchingAsync()
        {
            return await _context.Doctors
                .Include(d => d.Specializations)               
                .ToListAsync();
        }

        public async Task<Elderly?> GetElderlyForMatchingAsync(int elderlyId)
        {
            return await _context.Elderlies
                .FirstOrDefaultAsync(e => e.Id == elderlyId);
        }

    }
}

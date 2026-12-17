
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikTakip.Data;
using VeterinerKlinikTakip.Models;

namespace VeterinerKlinikTakip.Services
{
    public class VaccinationService
    {
        private readonly ApplicationDbContext _context;

        public VaccinationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<VaccinationRecord>> GetScheduleAsync(
            int petId)
        {
            return await _context.VaccinationRecords
                .Where(v => v.PetId == petId)
                .OrderByDescending(v => v.AdministeredAt)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}

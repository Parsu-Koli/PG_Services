using Data_Access_Layer.Data;
using Data_Access_Layer.Models;
using Data_Access_Layer.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace Data_Access_Layer.Repository.Implementation
{
    public class PgReposetory : IPgRepositoy
    {
        private readonly AppDbContext _context;

        public PgReposetory (AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Pg>> GetAllPgsAsync()
        {
            return await _context.Pgs.Include(u => u.Owner).ToListAsync();
        }

        public async Task<Pg?> GetPgByIdAsync(int id)
        {
            return await _context.Pgs
                .FirstOrDefaultAsync(Pg => Pg.Id == id);
        }

        public async Task<Pg> AddPgAsync(Pg pg)
        {
            pg.CreatedAt = DateTime.UtcNow;
            pg.UpdatedAt = DateTime.UtcNow;
            _context.Pgs.Add(pg);

            await _context.SaveChangesAsync();
            return pg;
        }

        public async Task<Pg> UpdatePgAsync(Pg pg)
        {
            var existingPg = await _context.Pgs.FirstOrDefaultAsync(p => p.Id == pg.Id);

            if (existingPg == null)
            {
                throw new Exception($"Pg with ID {pg.Id} not found.");
            }

            existingPg.Name = pg.Name;
            existingPg.Address = pg.Address;
            existingPg.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return existingPg;
        }

        public async Task<bool> DeletePgAsync(int id)
        {
            var pg = await _context.Pgs.FirstOrDefaultAsync(p => p.Id == id);

            if (pg == null)
                return false;

            _context.Pgs.Remove(pg);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

using AutoMapper;
using eventos_api.Data;
using eventos_api.Dtos;
using eventos_api.Entities;
using Microsoft.EntityFrameworkCore;

namespace eventos_api.Services
{
    public class LocalService(AppDbContext _context, IMapper _mapper)
    {
        public async Task<ICollection<Local>> FindAll()
        {
            return await _context.Locais.ToListAsync();
        }

        public async Task<Local?> FindById(int id)
        {
            return await _context.Locais.FindAsync(id);
        }

        public async Task<Local> Create(LocalDto data)
        {
            var local = _mapper.Map<Local>(data);

            await _context.Locais.AddAsync(local);
            await _context.SaveChangesAsync();

            return local;
        }

        public async Task<Local?> Update(int id, LocalDto data)
        {
            var local = await _context.Locais.FindAsync(id);
            if (local is null) return null;

            _mapper.Map(data, local);
            await _context.SaveChangesAsync();

            return local;
        }

        public async Task<bool> Delete(int id)
        {
            var local = await _context.Locais.FindAsync(id);
            if (local is null) return false;

            _context.Locais.Remove(local);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
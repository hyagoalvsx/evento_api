using AutoMapper;
using eventos_api.Data;
using eventos_api.Dtos;
using eventos_api.Entities;
using Microsoft.EntityFrameworkCore;

namespace eventos_api.Services
{
    public class IngressoService(AppDbContext _context, IMapper _mapper)
    {
        public async Task<ICollection<Ingresso>> FindAll()
        {
            return await _context.Ingressos
                .Include(i => i.Evento)
                .Include(i => i.Cliente)
                .ToListAsync();
        }

        public async Task<Ingresso?> FindById(int id)
        {
            return await _context.Ingressos
                .Include(i => i.Evento)
                .Include(i => i.Cliente)
                .FirstOrDefaultAsync(i => i.IdIngresso == id);
        }

        public async Task<Ingresso> Create(IngressoDto data)
        {
            var ingresso = _mapper.Map<Ingresso>(data);

            await _context.Ingressos.AddAsync(ingresso);
            await _context.SaveChangesAsync();

            return ingresso;
        }

        public async Task<Ingresso?> Update(int id, IngressoDto data)
        {
            var ingresso = await _context.Ingressos.FindAsync(id);
            if (ingresso is null) return null;

            _mapper.Map(data, ingresso);
            await _context.SaveChangesAsync();

            return ingresso;
        }

        public async Task<bool> Delete(int id)
        {
            var ingresso = await _context.Ingressos.FindAsync(id);
            if (ingresso is null) return false;

            _context.Ingressos.Remove(ingresso);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
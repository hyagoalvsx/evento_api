using AutoMapper;
using eventos_api.Data;
using eventos_api.Dtos;
using eventos_api.Entities;
using Microsoft.EntityFrameworkCore;

namespace eventos_api.Services
{
    public class EventoService(AppDbContext _context, IMapper _mapper)
    {
        public async Task<ICollection<Evento>> FindAll()
        {
            return await _context.Eventos
                .Include(e => e.Local)
                .ToListAsync();
        }

        public async Task<Evento?> FindById(int id)
        {
            return await _context.Eventos
                .Include(e => e.Local)
                .FirstOrDefaultAsync(e => e.IdEvento == id);
        }

        public async Task<Evento> Create(EventoDto data)
        {
            var evento = _mapper.Map<Evento>(data);

            await _context.Eventos.AddAsync(evento);
            await _context.SaveChangesAsync();

            return evento;
        }

        public async Task<Evento?> Update(int id, EventoDto data)
        {
            var evento = await _context.Eventos.FindAsync(id);
            if (evento is null) return null;

            _mapper.Map(data, evento);
            await _context.SaveChangesAsync();

            return evento;
        }

        public async Task<bool> Delete(int id)
        {
            var evento = await _context.Eventos.FindAsync(id);
            if (evento is null) return false;

            _context.Eventos.Remove(evento);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<ICollection<Ingresso>?> GetAllIngressosByEventoId(int id)
        {
            var evento = await _context.Eventos
                .Include(e => e.Ingressos)
                .FirstOrDefaultAsync(e => e.IdEvento == id);

            if (evento is null) return [];
            return evento.Ingressos ?? [];
        }
    }
}
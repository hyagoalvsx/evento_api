using AutoMapper;
using eventos_api.Data;
using eventos_api.Dtos;
using eventos_api.Entities;
using Microsoft.EntityFrameworkCore;

namespace eventos_api.Services
{
    public class ArtistaService(AppDbContext _context, IMapper _mapper)
    {
        public async Task<ICollection<Artista>> FindAll()
        {
            return await _context.Artistas.ToListAsync();
        }

        public async Task<Artista?> FindById(int id)
        {
            return await _context.Artistas.FindAsync(id);
        }

        public async Task<Artista> Create(ArtistaDto data)
        {
            var artista = _mapper.Map<Artista>(data);

            await _context.Artistas.AddAsync(artista);
            await _context.SaveChangesAsync();

            return artista;
        }

        public async Task<Artista?> Update(int id, ArtistaDto data)
        {
            var artista = await _context.Artistas.FindAsync(id);
            if (artista is null) return null;

            _mapper.Map(data, artista);
            await _context.SaveChangesAsync();

            return artista;
        }

        public async Task<bool> Delete(int id)
        {
            var artista = await _context.Artistas.FindAsync(id);
            if (artista is null) return false;

            _context.Artistas.Remove(artista);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
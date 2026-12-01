using AutoMapper;
using eventos_api.Data;
using eventos_api.Dtos;
using eventos_api.Entities;
using Microsoft.EntityFrameworkCore;

namespace eventos_api.Services
{
    public class ClienteService(AppDbContext _context, IMapper _mapper)
    {
        public async Task<ICollection<Cliente>> FindAll()
        {
            return await _context.Clientes.ToListAsync();
        }

        public async Task<Cliente?> FindById(int id)
        {
            return await _context.Clientes.FindAsync(id);
        }

        public async Task<Cliente> Create(ClienteDto data)
        {
            var cliente = _mapper.Map<Cliente>(data);

            await _context.Clientes.AddAsync(cliente);
            await _context.SaveChangesAsync();

            return cliente;
        }

        public async Task<Cliente?> Update(int id, ClienteDto data)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente is null) return null;

            _mapper.Map(data, cliente);
            await _context.SaveChangesAsync();

            return cliente;
        }

        public async Task<bool> Delete(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente is null) return false;

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<ICollection<Ingresso>?> GetAllIngressosByClienteId(int id)
        {
            var cliente = await _context.Clientes
                .Include(c => c.Ingressos)
                .FirstOrDefaultAsync(x => x.IdCliente == id);

            if (cliente is null) return [];
            return cliente.Ingressos ?? [];
        }
    }
}
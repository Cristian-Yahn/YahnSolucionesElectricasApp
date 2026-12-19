using Microsoft.EntityFrameworkCore;
using YahnApp.Application.Interfaces;
using YahnApp.Domain.entities;
using YahnApp.Infrastructure.Data;

namespace YahnApp.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AppDbContext _db;
    
    public ClienteRepository(AppDbContext db) => _db = db;
    
    public async Task<List<Cliente>> ListarAsync() => await _db.Clientes.AsNoTracking().ToListAsync();

    public async Task<Cliente?> ObtenerPorIdAsync(int id) => await _db.Clientes.FindAsync(id);

    public async Task<Cliente> AgregarAsync(Cliente cliente)
    {
        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync();
        return cliente;
    }

    public async Task ActualizarAsync(Cliente cliente)
    {
        _db.Clientes.Update(cliente);
        await _db.SaveChangesAsync();
    }
}
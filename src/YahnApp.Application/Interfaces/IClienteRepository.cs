using YahnApp.Domain.entities;

namespace YahnApp.Application.Interfaces;

public interface IClienteRepository
{
    Task<List<Cliente>> ListarAsync();
    Task<Cliente?> ObtenerPorIdAsync(int id);
    Task<Cliente> AgregarAsync(Cliente cliente);
    Task ActualizarAsync(Cliente cliente);
}
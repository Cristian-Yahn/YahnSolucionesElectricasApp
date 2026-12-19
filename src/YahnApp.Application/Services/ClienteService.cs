using YahnApp.Application.Interfaces;
using YahnApp.Domain.entities;


namespace YahnApp.Application.Services;

public class ClienteService
{
    private readonly IClienteRepository _repositorio;

    public ClienteService(IClienteRepository cliente)
    {
        _repositorio = cliente;
    }

    public Task<List<Cliente>> ListarAsync() => _repositorio.ListarAsync();

    public Task<Cliente?> ObtenerPorIdAsync(int id) => _repositorio.ObtenerPorIdAsync(id);

    public Task<Cliente> AgregarAsync(Cliente cliente) => _repositorio.AgregarAsync(cliente);

    public Task ActualizarAsync(Cliente cliente) => _repositorio.ActualizarAsync(cliente);
}
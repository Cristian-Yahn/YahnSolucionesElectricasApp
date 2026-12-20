using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using YahnApp.Application.Services;
using YahnApp.Domain.entities;
using YahnApp.Domain.enums;

namespace YahnApp.UI.ViewModels;

public partial class ClientesViewModel : ViewModelBase
{
    private readonly ClienteService _clienteService;
    private List<Cliente> _todos = new();

    private Cliente? _enEdicion;

    // --Pantalla--
    public ObservableCollection<Cliente> Clientes { get; } = new();
    
    public CategoriaPersona[] CategoriasPersona { get; } = Enum.GetValues<CategoriaPersona>();
    public CategoriaDocumento[] CategoriasDocumentos { get; } = Enum.GetValues<CategoriaDocumento>();

    [ObservableProperty] private Cliente? _seleccionado;
    [ObservableProperty] private string _busqueda = "";
    
    [ObservableProperty] private string? _mensajeError;
    
    //Campos del formulario
    [ObservableProperty] private string _nombre = "";
    [ObservableProperty] private CategoriaPersona _tipoPersona;
    [ObservableProperty] private string _documento = "";
    [ObservableProperty] private CategoriaDocumento _tipoDoc;
    [ObservableProperty] private string _calle = "";
    [ObservableProperty] private string _nro = "";
    [ObservableProperty] private string _ciudad = "";
    [ObservableProperty] private string _email = "";
    [ObservableProperty] private string _telefono = "";
    [ObservableProperty] private string _titulo = "Nuevo Cliente";
    [ObservableProperty] private string? _mensajeOk;

    public ClientesViewModel(ClienteService clienteService)
    {
        _clienteService = clienteService;
        _ = CargarAsync();
    }
    
    //--Reacciones a cambios--
    partial void OnSeleccionadoChanged(Cliente? value)
    {
        if (value is null) return;
        
        _enEdicion = value;
        Titulo = $"Editando : {value.Nombre}";
        MensajeError = null;
        MensajeOk = null;
        
        Nombre = value.Nombre;
        TipoPersona = value.TipoPersona;
        Documento = value.Documento;
        TipoDoc = value.TipoDoc;
        Calle = value.Calle;
        Nro = value.Nro;
        Ciudad = value.Ciudad;
        Email = value.Email ?? "";
        Telefono = value.Telefono ?? "";
    }

    partial void OnBusquedaChanged(string value) => Filtrar();
    
    //Comandos
    [RelayCommand]
    private async Task CargarAsync()
    {
        try
        {
            _todos = await _clienteService.ListarAsync();
            Filtrar();   
        }
        catch (Exception)
        {
            MensajeError = "No se pudo cargar la lista";
        }
    }

    [RelayCommand]
    private void Nuevo()
    {
        _enEdicion = null;
        Seleccionado = null;
        Titulo = "Nuevo cliente";

        Nombre = "";
        TipoPersona = CategoriaPersona.Persona;
        Documento = "";
        TipoDoc = CategoriaDocumento.CUIT;
        Calle = "";
        Nro = "";
        Ciudad = "";
        Email = "";
        Telefono = "";

        MensajeError = null;
        MensajeOk = null;
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        MensajeError = null;
        MensajeOk = null;

        if (!ValidarObligatorios()) return;

        var esModificacion = _enEdicion is not null;
        
        try
        {
            if (_enEdicion is null)
            {
                // Alta de objeto
                var nuevo = new Cliente(Nombre, TipoPersona, Documento, TipoDoc, Calle, Nro, Ciudad, NullSiVacio(Email), NullSiVacio(Telefono));
                await _clienteService.AgregarAsync(nuevo);
            }
            else
            {
                _enEdicion.Nombre = Nombre;
                _enEdicion.TipoPersona = TipoPersona;
                _enEdicion.Documento = Documento;
                _enEdicion.TipoDoc = TipoDoc;
                _enEdicion.Calle = Calle;
                _enEdicion.Nro = Nro;
                _enEdicion.Ciudad = Ciudad;
                _enEdicion.Email = NullSiVacio(Email);
                _enEdicion.Telefono = NullSiVacio(Telefono);

                await _clienteService.ActualizarAsync(_enEdicion);
            }
            
            Nuevo();
            await CargarAsync();
            MensajeOk = esModificacion ? "Cambios guardados" : "Cliente creado";
        }
        catch (ArgumentException ex)
        {
            MensajeError = ex.Message;
        }
        catch (Exception)
        {
            MensajeError = "No se pudo guardar. Intenta de nuevo";
        }
    }


    //Auxiliar
    private void Filtrar()
    {
        var texto = Busqueda.Trim();
        var filtrados = _todos.Where(p => p.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase));
        
        Clientes.Clear();
        foreach (var c in filtrados) Clientes.Add(c);
    }

    private bool ValidarObligatorios()
    {
        var faltantes = new List<string?>();

        if (string.IsNullOrWhiteSpace(Nombre)) faltantes.Add("Nombre");
        if (string.IsNullOrWhiteSpace(Documento)) faltantes.Add("Numero de documento");
        if (string.IsNullOrWhiteSpace(Calle)) faltantes.Add("Calle");
        if (string.IsNullOrWhiteSpace(Nro)) faltantes.Add("Numero del domicilio");
        if (string.IsNullOrWhiteSpace(Ciudad)) faltantes.Add("Ciudad");

        if (faltantes.Count == 0) return true;

        MensajeError = "Campo obligatorio: " + string.Join(", ", faltantes);
        return false;
    }

    private static string? NullSiVacio(string Texto) => string.IsNullOrWhiteSpace(Texto) ? null : Texto.Trim();

}
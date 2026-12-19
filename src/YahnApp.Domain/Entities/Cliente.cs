using YahnApp.Domain.enums;

namespace YahnApp.Domain.entities;

public class Cliente
{
    public int IdCliente {get; private set;}
    private string _nombre = string.Empty;
    public string Nombre {get {return _nombre;} set
        {
            ValidarRequerido(value, "Nombre");
            _nombre = value;
        }
    }
    public CategoriaPersona TipoPersona {get; set;}
    public string Documento {get; set;}
    public CategoriaDocumento TipoDoc {get; set;}
    public string Calle {get; set;}
    public string Nro {get; set;}
    public string Ciudad {get; set;}
    public string? Email {get; set;}
    public string? Telefono {get; set;}

    private static void ValidarRequerido(string valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new ArgumentException($"Campo obligatorio: {campo}");
    }

    public Cliente(string nombre, CategoriaPersona tipoPersona, string documento, CategoriaDocumento tipoDoc, string calle, string nro, string ciudad, string? email, string? telefono)
    {
        ValidarRequerido(documento, "NumeroDocumento");
        ValidarRequerido(calle, "Calle");
        ValidarRequerido(nro, "Numero");
        ValidarRequerido(ciudad, "Ciudad");

        Nombre = nombre;
        TipoPersona = tipoPersona;
        Documento = documento;
        TipoDoc = tipoDoc;
        Calle = calle;
        Nro = nro;
        Ciudad = ciudad;
        Email = email;
        Telefono = telefono;
    }
}

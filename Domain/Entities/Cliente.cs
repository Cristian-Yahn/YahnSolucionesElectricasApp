namespace DefaultNamespace;

public enum CategoriaPersona
{
    Persona,
    Consorcio
}

public enum CategoriaDocumento
{
    CUIT,
    CUIL,
    DNI,
    Pasaporte
}

public class Cliente
{
    public int idCliente {get; private set;}
    private string _nombre;
    public string Nombre {get {return _nombre;} set
        {
            if (string.IsNullOrWhiteSpace(Nombre))
                throw new ArgumentException($"{valor} es obligatorio");
                _nombre = Nombre;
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
            throw new ArgumentException($"{campo} es obligatorio");
    }

    public Cliente(string nombre, CategoriaPersona persona, string documento,CategoriaDocumento tipo, string calle, string nro, string ciudad, string? email, string? telefono)
    {
        ValidarRequerido(nombre, "El nombre");
        ValidarRequerido(documento, "El numero de documento");
        ValidarRequerido(calle, "La calle");
        ValidarRequerido(nro, "El numero del domicilio");
        ValidarRequerido(ciudad, "La ciudad del domicilio");

        Nombre = nombre;
        TipoPersona = persona;
        Documento = documento;
        TipoDoc = tipo;
        Calle = calle;
        Nro = nro;
        Ciudad = ciudad;
        Email = email;
        Telefono = telefono;
    }
}

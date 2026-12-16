using Microsoft.EntityFrameworkCore;
using YahnApp.Domain.entities;

namespace YahnApp.Infrastructure.Data;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }
    
    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(e =>
        {
            e.HasKey(x => x.IdCliente);
            e.Property(x => x.Nombre).IsRequired();
            e.Property(x => x.TipoPersona).IsRequired();
            e.HasIndex(x => x.Documento);
            e.Property(x => x.TipoDoc).IsRequired();
            e.Property(x => x.Calle).IsRequired();
            e.Property(x => x.Nro).IsRequired();
            e.Property(x => x.Ciudad).IsRequired();
            e.Property(x => x.Email);
            e.Property(x => x.Telefono);
        });
    }
}
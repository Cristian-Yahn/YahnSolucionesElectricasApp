using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YahnApp.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261216235755_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Clientes",
            columns: table => new
            {
                IdCliente = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nombre = table.Column<string>(type: "TEXT", nullable: false),
                TipoPersona = table.Column<int>(type: "INTEGER", nullable: false),
                Documento = table.Column<string>(type: "TEXT", nullable: false),
                TipoDoc = table.Column<int>(type: "INTEGER", nullable: false),
                Calle = table.Column<string>(type: "TEXT", nullable: false),
                Nro = table.Column<string>(type: "TEXT", nullable: false),
                Ciudad = table.Column<string>(type: "TEXT", nullable: false),
                Email = table.Column<string>(type: "TEXT", nullable: true),
                Telefono = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clientes", x => x.IdCliente);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Clientes_Documento",
            table: "Clientes",
            column: "Documento");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Clientes");
    }
}

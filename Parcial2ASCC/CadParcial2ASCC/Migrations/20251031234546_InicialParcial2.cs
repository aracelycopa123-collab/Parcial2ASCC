using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CadParcial2ASCC.Migrations
{
    public partial class InicialParcial2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Canal",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Frecuencia = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false) // <-- corregido
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Canal", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Programa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdCanal = table.Column<int>(type: "int", nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Duracion = table.Column<int>(type: "int", nullable: false),
                    Productor = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FechaEstreno = table.Column<DateTime>(type: "date", nullable: false), // <-- tipo DATE
                    Estado = table.Column<short>(type: "smallint", nullable: false) // <-- tipo smallint
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Programa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Programa_Canal",
                        column: x => x.IdCanal,
                        principalTable: "Canal",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Programa_IdCanal",
                table: "Programa",
                column: "IdCanal");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Programa");

            migrationBuilder.DropTable(
                name: "Canal");
        }
    }
}

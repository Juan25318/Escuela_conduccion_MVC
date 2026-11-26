using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVC_Seguimiento3.Migrations
{
    /// <inheritdoc />
    public partial class AgregarIndiceUnicoInscripcion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Inscripciones_Correo_CursoId",
                table: "Inscripciones",
                columns: new[] { "Correo", "CursoId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Inscripciones_Correo_CursoId",
                table: "Inscripciones");
        }
    }
}

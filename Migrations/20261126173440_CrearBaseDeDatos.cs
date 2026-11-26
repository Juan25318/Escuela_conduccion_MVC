using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MVC_Seguimiento3.Migrations
{
    /// <inheritdoc />
    public partial class CrearBaseDeDatos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cursos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Categoria = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Duracion = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Horario = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(12,0)", precision: 12, scale: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cursos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Inscripciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Edad = table.Column<int>(type: "int", nullable: false),
                    CursoId = table.Column<int>(type: "int", nullable: false),
                    ClasesExtra = table.Column<bool>(type: "bit", nullable: false),
                    Material = table.Column<bool>(type: "bit", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inscripciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inscripciones_Cursos_CursoId",
                        column: x => x.CursoId,
                        principalTable: "Cursos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Cursos",
                columns: new[] { "Id", "Categoria", "Duracion", "Horario", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, "Automóvil", "4 semanas", "Lunes a Viernes, 9:00 AM - 12:00 PM", "Curso de Conducción de Automóvil", 800m },
                    { 2, "Motocicleta", "4 semanas", "Lunes a Viernes, 1:00 PM - 4:00 PM", "Curso de Conducción de Motocicleta", 400m },
                    { 3, "Camión", "6 semanas", "Lunes a Viernes, 9:00 AM - 12:00 PM", "Curso de Conducción de Camiones", 1200m },
                    { 4, "Conducción Defensiva", "2 semanas", "Lunes a Viernes, 1:00 PM - 4:00 PM", "Curso de Conducción Defensiva Básica", 300m },
                    { 5, "Conducción Defensiva", "3 semanas", "Lunes a Viernes, 9:00 AM - 12:00 PM", "Curso de Conducción Defensiva Avanzada", 500m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inscripciones_CursoId",
                table: "Inscripciones",
                column: "CursoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Inscripciones");

            migrationBuilder.DropTable(
                name: "Cursos");
        }
    }
}

using Microsoft.EntityFrameworkCore;
using MVC_Seguimiento3.Models;

namespace MVC_Seguimiento3.Data;

public class EscuelaDbContext : DbContext
{
    public EscuelaDbContext(DbContextOptions<EscuelaDbContext> options) : base(options)
    {
    }

    // Cada DbSet se convierte en una tabla
    public DbSet<Curso> Cursos => Set<Curso>();
    public DbSet<Inscripcion> Inscripciones => Set<Inscripcion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Un Curso tiene muchas Inscripciones
        modelBuilder.Entity<Inscripcion>()
            .HasOne(i => i.Curso)
            .WithMany(c => c.Inscripciones)
            .HasForeignKey(i => i.CursoId)
            .OnDelete(DeleteBehavior.Restrict);   // no deja borrar un curso que tiene inscripciones

        modelBuilder.Entity<Inscripcion>()
            .Property(i => i.Edad)
            .IsRequired();
            
        //Una persona no puede inscribirse dos veces en el mismo curso
        modelBuilder.Entity<Inscripcion>()
            .HasIndex(i => new { i.Correo, i.CursoId })
            .IsUnique();

        modelBuilder.Entity<Curso>()
            .Property(c => c.Precio)
            .HasPrecision(12, 0);

        // Datos iniciales
        modelBuilder.Entity<Curso>().HasData(
            new Curso { Id = 1, Categoria = "Automóvil", Nombre = "Curso de Conducción de Automóvil",
                        Duracion = "4 semanas", Horario = "Lunes a Viernes, 9:00 AM - 12:00 PM", Precio = 800 },
            new Curso { Id = 2, Categoria = "Motocicleta", Nombre = "Curso de Conducción de Motocicleta",
                        Duracion = "4 semanas", Horario = "Lunes a Viernes, 1:00 PM - 4:00 PM", Precio = 400 },
            new Curso { Id = 3, Categoria = "Camión", Nombre = "Curso de Conducción de Camiones",
                        Duracion = "6 semanas", Horario = "Lunes a Viernes, 9:00 AM - 12:00 PM", Precio = 1200 },
            new Curso { Id = 4, Categoria = "Conducción Defensiva", Nombre = "Curso de Conducción Defensiva Básica",
                        Duracion = "2 semanas", Horario = "Lunes a Viernes, 1:00 PM - 4:00 PM", Precio = 300 },
            new Curso { Id = 5, Categoria = "Conducción Defensiva", Nombre = "Curso de Conducción Defensiva Avanzada",
                        Duracion = "3 semanas", Horario = "Lunes a Viernes, 9:00 AM - 12:00 PM", Precio = 500 }
        );
    }
}
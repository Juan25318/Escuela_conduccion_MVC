using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Seguimiento3.Data;
using MVC_Seguimiento3.Models;

namespace MVC_Seguimiento3.Controllers;

public class CursosController : Controller
{
    private readonly EscuelaDbContext _db;

    public CursosController(EscuelaDbContext db)
    {
        _db = db;
    }

    // Lista de cursos con el número de inscritos de cada uno
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var cursos = await _db.Cursos
            .Include(c => c.Inscripciones)
            .OrderBy(c => c.Id)
            .ToListAsync();

        return View(cursos);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View("Formulario", new Curso());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Curso curso)
    {
        if (!ModelState.IsValid)
        {
            return View("Formulario", curso);
        }

        _db.Cursos.Add(curso);
        await _db.SaveChangesAsync();

        TempData["Mensaje"] = $"El curso «{curso.Nombre}» fue creado.";
        TempData["Tipo"] = "success";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var curso = await _db.Cursos.FindAsync(id);

        if (curso == null)
        {
            return NotFound();
        }

        return View("Formulario", curso);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Curso datos)
    {
        var curso = await _db.Cursos.FindAsync(id);

        if (curso == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            datos.Id = id;
            return View("Formulario", datos);
        }

        curso.Categoria = datos.Categoria;
        curso.Nombre = datos.Nombre;
        curso.Duracion = datos.Duracion;
        curso.Horario = datos.Horario;
        curso.Precio = datos.Precio;

        await _db.SaveChangesAsync();

        TempData["Mensaje"] = "El curso fue actualizado.";
        TempData["Tipo"] = "success";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var curso = await _db.Cursos.FindAsync(id);

        if (curso == null)
        {
            TempData["Mensaje"] = "No se encontró el curso.";
            TempData["Tipo"] = "danger";
        }
        else if (await _db.Inscripciones.AnyAsync(i => i.CursoId == id))
        {
            // No se puede borrar un curso que tiene inscripciones
            TempData["Mensaje"] = "No se puede eliminar un curso que tiene inscripciones.";
            TempData["Tipo"] = "danger";
        }
        else
        {
            _db.Cursos.Remove(curso);
            await _db.SaveChangesAsync();

            TempData["Mensaje"] = "El curso fue eliminado.";
            TempData["Tipo"] = "warning";
        }

        return RedirectToAction(nameof(Index));
    }
}
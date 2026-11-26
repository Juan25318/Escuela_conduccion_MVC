using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Seguimiento3.Data;
using MVC_Seguimiento3.Models;

namespace MVC_Seguimiento3.Controllers;

public class InscripcionesController : Controller
{
    private readonly EscuelaDbContext _db;

    public InscripcionesController(EscuelaDbContext db)
    {
        _db = db;
    }

    // READ: lista con filtro por curso (GET)
    [HttpGet]
    public async Task<IActionResult> Index(int? cursoId)
    {
        // Include trae también el Curso de cada inscripción (equivale a un JOIN en SQL)
        var consulta = _db.Inscripciones.Include(i => i.Curso).AsQueryable();

        if (cursoId.HasValue)
        {
            consulta = consulta.Where(i => i.CursoId == cursoId.Value);
        }

        var modelo = new ListadoInscripciones
        {
            Inscripciones = await consulta.OrderBy(i => i.Id).ToListAsync(),
            Cursos = await _db.Cursos.OrderBy(c => c.Nombre).ToListAsync(),
            CursoSeleccionado = cursoId
        };

        return View(modelo);
    }

    // CREATE: muestra el formulario (GET)
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CargarCursos();
        return View(new Inscripcion());
    }

    // CREATE: guarda en la base de datos (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Inscripcion inscripcion)
    {
        Limpiar(inscripcion);

        var curso = await _db.Cursos.FindAsync(inscripcion.CursoId);

        if (curso == null)
        {
            ModelState.AddModelError(nameof(Inscripcion.CursoId), "El curso seleccionado no existe.");
        }
        else if (await _db.Inscripciones.AnyAsync(i => i.Correo == inscripcion.Correo && i.CursoId == inscripcion.CursoId))
        {
            ModelState.AddModelError(nameof(Inscripcion.Correo), "Ya existe una inscripción con ese correo para este curso.");
        }

        if (!ModelState.IsValid)
        {
            await CargarCursos();
            return View(inscripcion);
        }

        inscripcion.FechaRegistro = DateTime.UtcNow;
        _db.Inscripciones.Add(inscripcion);      // marca el registro para insertar
        await _db.SaveChangesAsync();            // ejecuta el INSERT en SQL Server

        TempData["Mensaje"] = $"¡{inscripcion.Nombre} quedó inscrito en el {curso!.Nombre}!";
        TempData["Tipo"] = "success";

        return RedirectToAction(nameof(Index));
    }

    // UPDATE: muestra el formulario con los datos actuales (GET)
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var inscripcion = await _db.Inscripciones.FindAsync(id);

        if (inscripcion == null)
        {
            return NotFound();
        }

        await CargarCursos();
        return View(inscripcion);
    }

    // UPDATE: guarda los cambios (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Inscripcion datos)
    {
        var inscripcion = await _db.Inscripciones.FindAsync(id);

        if (inscripcion == null)
        {
            return NotFound();
        }

        Limpiar(datos);

        var curso = await _db.Cursos.FindAsync(datos.CursoId);

        if (curso == null)
        {
            ModelState.AddModelError(nameof(Inscripcion.CursoId), "El curso seleccionado no existe.");
        }
        else if (await _db.Inscripciones.AnyAsync(i => i.Id != id && i.Correo == datos.Correo && i.CursoId == datos.CursoId))
        {
            ModelState.AddModelError(nameof(Inscripcion.Correo), "Ya existe una inscripción con ese correo para este curso.");
        }

        if (!ModelState.IsValid)
        {
            datos.Id = id;
            await CargarCursos();
            return View(datos);
        }

        inscripcion.Nombre = datos.Nombre;
        inscripcion.Correo = datos.Correo;
        inscripcion.Telefono = datos.Telefono;
        inscripcion.Edad = datos.Edad;
        inscripcion.CursoId = datos.CursoId;
        inscripcion.ClasesExtra = datos.ClasesExtra;
        inscripcion.Material = datos.Material;

        await _db.SaveChangesAsync();            // EF detecta los cambios y ejecuta el UPDATE

        TempData["Mensaje"] = "La inscripción fue actualizada.";
        TempData["Tipo"] = "success";

        return RedirectToAction(nameof(Index));
    }

    // DELETE (POST)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var inscripcion = await _db.Inscripciones.FindAsync(id);

        if (inscripcion == null)
        {
            TempData["Mensaje"] = "No se encontró la inscripción.";
            TempData["Tipo"] = "danger";
        }
        else
        {
            _db.Inscripciones.Remove(inscripcion);
            await _db.SaveChangesAsync();        // ejecuta el DELETE

            TempData["Mensaje"] = "La inscripción fue eliminada.";
            TempData["Tipo"] = "warning";
        }

        return RedirectToAction(nameof(Index));
    }

    // Llena la lista desplegable de cursos desde la base de datos
    private async Task CargarCursos()
    {
        ViewBag.Cursos = await _db.Cursos.OrderBy(c => c.Nombre).ToListAsync();
    }

    private static void Limpiar(Inscripcion i)
    {
        i.Nombre = i.Nombre?.Trim() ?? "";
        i.Correo = i.Correo?.Trim() ?? "";
        i.Telefono = i.Telefono?.Trim() ?? "";
    }
}
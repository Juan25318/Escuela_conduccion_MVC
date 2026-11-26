using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Seguimiento3.Data;
using MVC_Seguimiento3.Models;

namespace MVC_Seguimiento3.Controllers;

public class HomeController : Controller
{
    private readonly EscuelaDbContext _db;

    public HomeController(EscuelaDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var cursos = await _db.Cursos.OrderBy(c => c.Id).ToListAsync();
        return View(cursos);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
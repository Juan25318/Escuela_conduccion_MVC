using Microsoft.EntityFrameworkCore;
using MVC_Seguimiento3.Data;

var builder = WebApplication.CreateBuilder(args);

// Habilita controladores y vistas Razor MVC
builder.Services.AddControllersWithViews();

// Conexión a SQL Server: la cadena se lee de appsettings.json
builder.Services.AddDbContext<EscuelaDbContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("EscuelaDb")));

var puerto = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(puerto))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{puerto}");
}

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
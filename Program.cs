using Microsoft.EntityFrameworkCore;
using Actividad04Middleware.Interfaces;
using Actividad04Middleware.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<Actividad04Middleware.Data.ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")).UseSnakeCaseNamingConvention());

// Registrar el repositorio genérico (Patrón Repository)
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

var app = builder.Build();
using (var alcance = app.Services.CreateScope())
{
    var db = alcance.ServiceProvider.GetRequiredService<Actividad04Middleware.Data.ApplicationDbContext>();
    await Actividad04Middleware.Data.InicializadorDatos.InicializarAsync(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// MIDDLEWARE DE MONITOREO
// Mide el tiempo de procesamiento de cada petición HTTP.
// Aplica el principio de responsabilidad única (SRP).

app.Use(async (context, next) =>
{
    var timer = System.Diagnostics.Stopwatch.StartNew();

    // Añadimos un encabezado de seguimiento a la respuesta
    context.Response.Headers.Append(
        "X-Server-Performance", "Tracking");

    // Continuamos con el siguiente componente
    await next();

    // Detenemos el cronómetro
    timer.Stop();

    var elapsedMs = timer.ElapsedMilliseconds;

    // Registramos el rendimiento en la consola
    Console.WriteLine(
        $"[MONITOR] {context.Request.Method} " +
        $"{context.Request.Path} - {elapsedMs}ms");
});

// MIDDLEWARE DE SITEMAP DINÁMICO
// Genera un mapa XML para facilitar la indexación
// de las páginas de nuestra tienda.

app.Map("/sitemap.xml", (appBuilder) =>
{
    appBuilder.Run(async context =>
    {
        context.Response.ContentType = "application/xml";

        var sitemapContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"">
    <url>
        <loc>https://laeconomica.com/</loc>
        <priority>1.0</priority>
    </url>
    <url>
        <loc>https://laeconomica.com/Productos</loc>
        <priority>0.8</priority>
    </url>
    <url>
        <loc>https://laeconomica.com/Ofertas</loc>
        <priority>0.9</priority>
    </url>
</urlset>";

        await context.Response.WriteAsync(sitemapContent);
    });
});

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();


using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Actividad04Middleware.Interfaces;
using Actividad04Middleware.Repositories;

var cultura = new System.Globalization.CultureInfo("es-BO");
cultura.NumberFormat.NumberDecimalSeparator = ".";
cultura.NumberFormat.NumberGroupSeparator = ",";
System.Globalization.CultureInfo.DefaultThreadCurrentCulture = cultura;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<Actividad04Middleware.Data.ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")).UseSnakeCaseNamingConvention());

// Identity: usuarios, contraseñas y roles
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 8;
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddErrorDescriber<Actividad04Middleware.Data.ErroresIdentityEspanol>()
    .AddRoles<IdentityRole>() // Necesario para usar roles
    .AddEntityFrameworkStores<Actividad04Middleware.Data.ApplicationDbContext>();

// Rutas propias de inicio de sesión y acceso denegado
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Registrar el repositorio genérico (Patrón Repository)
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddScoped<Actividad04Middleware.Services.IReportService, Actividad04Middleware.Services.ReportService>();
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

var app = builder.Build();
using (var alcance = app.Services.CreateScope())
{
    var db = alcance.ServiceProvider.GetRequiredService<Actividad04Middleware.Data.ApplicationDbContext>();
    await db.Database.MigrateAsync();
    await Actividad04Middleware.Data.InicializadorDatos.InicializarAsync(db);
    if (app.Environment.IsDevelopment()) await Actividad04Middleware.Data.DatosDemostracion.InicializarAsync(db);

    // Data Seeding de roles
    var roleManager = alcance.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var rol in new[] { "Admin", "Usuario" })
    {
        if (!await roleManager.RoleExistsAsync(rol))
            await roleManager.CreateAsync(new IdentityRole(rol));
    }

    // Administrador inicial: las credenciales vienen de la configuración, no del código
    var correo = app.Configuration["Admin:Email"];
    var clave = app.Configuration["Admin:Password"];
    if (!string.IsNullOrWhiteSpace(correo) && !string.IsNullOrWhiteSpace(clave))
    {
        var userManager = alcance.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        if (await userManager.FindByEmailAsync(correo) == null)
        {
            var admin = new IdentityUser { UserName = correo, Email = correo };
            var resultado = await userManager.CreateAsync(admin, clave);
            if (resultado.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
            else
                app.Logger.LogWarning("No se creó el administrador: {Errores}",
                    string.Join(" ", resultado.Errors.Select(e => e.Description)));
        }
    }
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

app.UseAuthentication(); // ¿Quién eres?
app.UseAuthorization();  // ¿Qué puedes hacer?

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();


using Actividad04Middleware.Models;
using Microsoft.EntityFrameworkCore;

namespace Actividad04Middleware.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Farmacia> Farmacias { get; set; }
    public DbSet<Medicamento> Medicamentos { get; set; }
    public DbSet<Lote> Lotes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Farmacia>()
            .HasMany(f => f.Medicamentos)
            .WithOne(m => m.Farmacia)
            .HasForeignKey(m => m.FarmaciaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Medicamento>()
            .HasMany(m => m.Lotes)
            .WithOne(l => l.Medicamento)
            .HasForeignKey(l => l.MedicamentoId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configuracion de precision para valores monetarios.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var propiedades = entityType.GetProperties()
                .Where(p => p.ClrType == typeof(decimal) ||
                            p.ClrType == typeof(decimal?));

            foreach (var propiedad in propiedades)
            {
                propiedad.SetPrecision(18);
                propiedad.SetScale(2);
            }
        }
    }
}

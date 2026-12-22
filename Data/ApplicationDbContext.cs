using Actividad04Middleware.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Actividad04Middleware.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Farmacia> Farmacias => Set<Farmacia>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<Medicamento> Medicamentos => Set<Medicamento>();
    public DbSet<Compra> Compras => Set<Compra>();
    public DbSet<DetalleCompra> DetallesCompras => Set<DetalleCompra>();
    public DbSet<Lote> Lotes => Set<Lote>();
    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Nombres estándar de las tablas de Identity (sin convención snake_case)
        modelBuilder.Entity<IdentityUser>().ToTable("AspNetUsers");
        modelBuilder.Entity<IdentityRole>().ToTable("AspNetRoles");
        modelBuilder.Entity<IdentityUserRole<string>>().ToTable("AspNetUserRoles");
        modelBuilder.Entity<IdentityUserClaim<string>>().ToTable("AspNetUserClaims");
        modelBuilder.Entity<IdentityUserLogin<string>>().ToTable("AspNetUserLogins");
        modelBuilder.Entity<IdentityUserToken<string>>().ToTable("AspNetUserTokens");
        modelBuilder.Entity<IdentityRoleClaim<string>>().ToTable("AspNetRoleClaims");

        modelBuilder.Entity<Farmacia>(e =>
        {
            e.ToTable("farmacias", t =>
                t.HasCheckConstraint("ck_farmacias_nombre", "length(trim(nombre)) >= 2"));
            e.HasIndex(x => x.Nit).IsUnique();
            e.Property(x => x.FechaCreacion).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Categoria>(e =>
        {
            e.ToTable("categorias", t =>
                t.HasCheckConstraint("ck_categorias_nombre", "length(trim(nombre)) >= 2"));
            e.HasIndex(x => x.Nombre).IsUnique();
            e.Property(x => x.Activa).HasDefaultValue(true);
        });

        modelBuilder.Entity<Proveedor>(e =>
        {
            e.ToTable("proveedores", t =>
                t.HasCheckConstraint("ck_proveedores_razon_social", "length(trim(razon_social)) >= 2"));
            e.Property(x => x.Activo).HasDefaultValue(true);
        });

        modelBuilder.Entity<Medicamento>(e =>
        {
            e.ToTable("medicamentos", t =>
            {
                t.HasCheckConstraint("ck_medicamentos_stock_minimo", "stock_minimo >= 0");
                t.HasCheckConstraint("ck_medicamentos_nombre", "length(trim(nombre)) >= 2");
            });
            e.HasIndex(x => x.CodigoBarras).IsUnique();
            e.Property(x => x.StockMinimo).HasDefaultValue(0);
            e.Property(x => x.RequiereReceta).HasDefaultValue(false);
            e.Property(x => x.Activo).HasDefaultValue(true);
            e.Property(x => x.FechaCreacion).HasDefaultValueSql("CURRENT_TIMESTAMP");

            e.HasOne(x => x.Farmacia)
                .WithMany(x => x.Medicamentos)
                .HasForeignKey(x => x.FarmaciaId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Categoria)
                .WithMany(x => x.Medicamentos)
                .HasForeignKey(x => x.CategoriaId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Compra>(e =>
        {
            e.ToTable("compras", t =>
            {
                t.HasCheckConstraint("ck_compras_total", "total >= 0");
                t.HasCheckConstraint("ck_compras_estado",
                    "estado IN ('REGISTRADA', 'ANULADA')");
            });

            e.HasIndex(x => new { x.ProveedorId, x.NumeroDocumento }).IsUnique();
            e.HasIndex(x => x.FechaCompra);
            e.Property(x => x.FechaCompra).HasDefaultValueSql("CURRENT_DATE");
            e.Property(x => x.Estado).HasDefaultValue("REGISTRADA");
            e.Property(x => x.Total).HasDefaultValue(0m);
            e.Property(x => x.FechaRegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");

            e.HasOne(x => x.Proveedor)
                .WithMany(x => x.Compras)
                .HasForeignKey(x => x.ProveedorId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Farmacia)
                .WithMany()
                .HasForeignKey(x => x.FarmaciaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DetalleCompra>(e =>
        {
            e.ToTable("detalle_compras", t =>
            {
                t.HasCheckConstraint("ck_detalle_compras_cantidad", "cantidad > 0");
                t.HasCheckConstraint("ck_detalle_compras_precio", "precio_unitario > 0");
            });

            e.Property(x => x.Subtotal)
                .HasComputedColumnSql("cantidad * precio_unitario", stored: true);

            e.HasOne(x => x.Compra)
                .WithMany(x => x.Detalles)
                .HasForeignKey(x => x.CompraId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Medicamento)
                .WithMany()
                .HasForeignKey(x => x.MedicamentoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Lote>(e =>
        {
            e.ToTable("lotes", t =>
            {
                t.HasCheckConstraint("ck_lotes_cantidad_inicial", "cantidad_inicial > 0");
                t.HasCheckConstraint("ck_lotes_cantidad_actual", "cantidad_actual >= 0");
                t.HasCheckConstraint("ck_lotes_precio_compra", "precio_compra > 0");
                t.HasCheckConstraint("ck_lotes_fechas", "fecha_fabricacion IS NULL OR fecha_vencimiento > fecha_fabricacion");
            });

            e.HasIndex(x => new { x.MedicamentoId, x.CodigoLote }).IsUnique();
            e.HasIndex(x => x.DetalleCompraId).IsUnique();
            e.HasIndex(x => x.FechaVencimiento);
            e.Property(x => x.FechaRegistro).HasDefaultValueSql("CURRENT_TIMESTAMP");

            e.HasOne(x => x.Medicamento)
                .WithMany(x => x.Lotes)
                .HasForeignKey(x => x.MedicamentoId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.DetalleCompra)
                .WithOne(x => x.Lote)
                .HasForeignKey<Lote>(x => x.DetalleCompraId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MovimientoInventario>(e =>
        {
            e.ToTable("movimientos_inventario", t =>
            {
                t.HasCheckConstraint(
                    "ck_movimientos_tipo",
                    "tipo IN ('ENTRADA', 'SALIDA', 'AJUSTE_POSITIVO', 'AJUSTE_NEGATIVO', 'VENCIMIENTO', 'DEVOLUCION')");
                t.HasCheckConstraint("ck_movimientos_cantidad", "cantidad > 0");
            });

            e.HasIndex(x => new { x.LoteId, x.FechaMovimiento });

            e.Property(x => x.FechaMovimiento).HasDefaultValueSql("CURRENT_TIMESTAMP");

            e.HasOne(x => x.Lote)
                .WithMany()
                .HasForeignKey(x => x.LoteId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var propiedad in entityType.GetProperties()
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                propiedad.SetPrecision(18);
                propiedad.SetScale(2);
            }
        }
    }
}








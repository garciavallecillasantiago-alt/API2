using Microsoft.EntityFrameworkCore;
using FoodPassAPI.Models;

namespace FoodPassAPI.Context;

public class ModelContext : DbContext
{
    public ModelContext(DbContextOptions<ModelContext> options) : base(options) { }

    // ── DbSets ───────────────────────────────────────────────────────────────
    public DbSet<Categoria>             Categorias             { get; set; }
    public DbSet<Rol>                   Roles                  { get; set; }
    public DbSet<Usuario>               Usuarios               { get; set; }
    public DbSet<Producto>              Productos              { get; set; }
    public DbSet<Pedido>                Pedidos                { get; set; }
    public DbSet<DetallePedido>         DetallePedidos         { get; set; }
    public DbSet<Pago>                  Pagos                  { get; set; }
    public DbSet<HistorialBeneficioSena> HistorialBeneficiosSena { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Tablas ───────────────────────────────────────────────────────────
        modelBuilder.Entity<Categoria>().ToTable("categorias");
        modelBuilder.Entity<Rol>().ToTable("roles");
        modelBuilder.Entity<Usuario>().ToTable("usuarios");
        modelBuilder.Entity<Producto>().ToTable("productos");
        modelBuilder.Entity<Pedido>().ToTable("pedidos");
        modelBuilder.Entity<DetallePedido>().ToTable("detalle_pedidos");
        modelBuilder.Entity<Pago>().ToTable("pagos");
        modelBuilder.Entity<HistorialBeneficioSena>().ToTable("historial_beneficios_sena");

        // ── Columna calculada (stored) ────────────────────────────────────
        modelBuilder.Entity<DetallePedido>()
            .Property(d => d.Subtotal)
            .HasComputedColumnSql("`cantidad` * `precio_unitario`", stored: true);

        // ── Índice único del historial ────────────────────────────────────
        modelBuilder.Entity<HistorialBeneficioSena>()
            .HasIndex(h => new { h.UsuarioId, h.FechaCanje })
            .IsUnique();
    }
}

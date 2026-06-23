using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodPassAPI.Models;

// ── Categorias ────────────────────────────────────────────────────────────────
public class Categoria
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(255)]
    [Column("descripcion")]
    public string? Descripcion { get; set; }

    public ICollection<Producto> Productos { get; set; } = [];
}

// ── Roles ─────────────────────────────────────────────────────────────────────
public class Rol
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(255)]
    [Column("descripcion")]
    public string? Descripcion { get; set; }

    public ICollection<Usuario> Usuarios { get; set; } = [];
}

// ── Usuarios ──────────────────────────────────────────────────────────────────
public class Usuario
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("rol_id")]
    public int RolId { get; set; }

    [Required, MaxLength(100)]
    [Column("nombre_completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    [Column("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    [Column("documento_identidad")]
    public string DocumentoIdentidad { get; set; } = string.Empty;

    [Column("es_beneficiario_sena")]
    public bool EsBeneficiarioSena { get; set; }

    [Column("fecha_registro")]
    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public Rol? Rol { get; set; }
    public ICollection<Pedido> Pedidos { get; set; } = [];
    public ICollection<HistorialBeneficioSena> HistorialBeneficios { get; set; } = [];
}

// ── Productos ─────────────────────────────────────────────────────────────────
public class Producto
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("categoria_id")]
    public int CategoriaId { get; set; }

    [Required, MaxLength(100)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Column("descripcion")]
    public string? Descripcion { get; set; }

    [Column("precio")]
    public decimal Precio { get; set; }

    [Column("stock_diario")]
    public int StockDiario { get; set; }

    [MaxLength(255)]
    [Column("imagen_url")]
    public string? ImagenUrl { get; set; }

    [Column("esta_activo")]
    public bool EstaActivo { get; set; } = true;

    public Categoria? Categoria { get; set; }
    public ICollection<DetallePedido> Detalles { get; set; } = [];
}

// ── Pedidos ───────────────────────────────────────────────────────────────────
public class Pedido
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("usuario_id")]
    public int UsuarioId { get; set; }

    [Column("fecha_pedido")]
    public DateTime FechaPedido { get; set; } = DateTime.UtcNow;

    [Column("total")]
    public decimal Total { get; set; }

    [MaxLength(20)]
    [Column("estado")]
    public string Estado { get; set; } = "Pendiente";

    public Usuario? Usuario { get; set; }
    public ICollection<DetallePedido> Detalles { get; set; } = [];
    public Pago? Pago { get; set; }
}

// ── DetallePedidos ────────────────────────────────────────────────────────────
public class DetallePedido
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("pedido_id")]
    public int PedidoId { get; set; }

    [Column("producto_id")]
    public int ProductoId { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Column("precio_unitario")]
    public decimal PrecioUnitario { get; set; }

    /// <summary>Columna calculada: cantidad * precio_unitario</summary>
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    [Column("subtotal")]
    public decimal Subtotal { get; set; }

    public Pedido? Pedido { get; set; }
    public Producto? Producto { get; set; }
}

// ── Pagos ─────────────────────────────────────────────────────────────────────
public class Pago
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("pedido_id")]
    public int PedidoId { get; set; }

    [Required, MaxLength(20)]
    [Column("metodo_pago")]
    public string MetodoPago { get; set; } = string.Empty;

    [MaxLength(100)]
    [Column("referencia_pago")]
    public string? ReferenciaPago { get; set; }

    [Column("monto")]
    public decimal Monto { get; set; }

    [Column("fecha_pago")]
    public DateTime FechaPago { get; set; } = DateTime.UtcNow;

    [MaxLength(20)]
    [Column("estado")]
    public string Estado { get; set; } = "Pendiente";

    public Pedido? Pedido { get; set; }
}

// ── HistorialBeneficiosSena ───────────────────────────────────────────────────
public class HistorialBeneficioSena
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("usuario_id")]
    public int UsuarioId { get; set; }

    [Column("fecha_canje")]
    public DateOnly FechaCanje { get; set; }

    [Column("hora_canje")]
    public TimeOnly HoraCanje { get; set; }

    [MaxLength(20)]
    [Column("estado")]
    public string Estado { get; set; } = "Aprobado";

    public Usuario? Usuario { get; set; }
}

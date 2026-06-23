using FoodPassAPI.Context;
using FoodPassAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodPassAPI.Controllers;

/// <summary>
/// Controlador principal de FoodPass.
/// Expone operaciones CRUD para: Categorías, Roles, Usuarios, Productos,
/// Pedidos, DetallePedidos, Pagos e Historial de Beneficios SENA.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ServiciosController : ControllerBase
{
    private readonly ModelContext _context;
    private readonly Servicio     _servicio;

    public ServiciosController(ModelContext context, Servicio servicio)
    {
        _context  = context;
        _servicio = servicio;
    }

    // ════════════════════════════════════════════════════════════════════════
    // CATEGORÍAS
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>Obtiene todas las categorías.</summary>
    [HttpGet("categorias")]
    public async Task<ActionResult<IEnumerable<Categoria>>> GetCategorias()
        => Ok(await _context.Categorias.ToListAsync());

    /// <summary>Obtiene una categoría por ID.</summary>
    [HttpGet("categorias/{id}")]
    public async Task<ActionResult<Categoria>> GetCategoria(int id)
    {
        var cat = await _context.Categorias.FindAsync(id);
        return cat is null ? NotFound() : Ok(cat);
    }

    /// <summary>Crea una nueva categoría.</summary>
    [HttpPost("categorias")]
    public async Task<ActionResult<Categoria>> PostCategoria(Categoria categoria)
    {
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetCategoria), new { id = categoria.Id }, categoria);
    }

    /// <summary>Actualiza parcialmente una categoría.</summary>
    [HttpPatch("categorias/{id}")]
    public async Task<IActionResult> PatchCategoria(int id, Categoria categoria)
    {
        if (id != categoria.Id) return BadRequest();
        _context.Entry(categoria).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Elimina una categoría.</summary>
    [HttpDelete("categorias/{id}")]
    public async Task<IActionResult> DeleteCategoria(int id)
    {
        var cat = await _context.Categorias.FindAsync(id);
        if (cat is null) return NotFound();
        _context.Categorias.Remove(cat);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // ════════════════════════════════════════════════════════════════════════
    // ROLES
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>Obtiene todos los roles.</summary>
    [HttpGet("roles")]
    public async Task<ActionResult<IEnumerable<Rol>>> GetRoles()
        => Ok(await _context.Roles.ToListAsync());

    /// <summary>Obtiene un rol por ID.</summary>
    [HttpGet("roles/{id}")]
    public async Task<ActionResult<Rol>> GetRol(int id)
    {
        var rol = await _context.Roles.FindAsync(id);
        return rol is null ? NotFound() : Ok(rol);
    }

    /// <summary>Crea un nuevo rol.</summary>
    [HttpPost("roles")]
    public async Task<ActionResult<Rol>> PostRol(Rol rol)
    {
        _context.Roles.Add(rol);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetRol), new { id = rol.Id }, rol);
    }

    /// <summary>Actualiza parcialmente un rol.</summary>
    [HttpPatch("roles/{id}")]
    public async Task<IActionResult> PatchRol(int id, Rol rol)
    {
        if (id != rol.Id) return BadRequest();
        _context.Entry(rol).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Elimina un rol.</summary>
    [HttpDelete("roles/{id}")]
    public async Task<IActionResult> DeleteRol(int id)
    {
        var rol = await _context.Roles.FindAsync(id);
        if (rol is null) return NotFound();
        _context.Roles.Remove(rol);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // ════════════════════════════════════════════════════════════════════════
    // USUARIOS
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>Obtiene todos los usuarios (incluye su rol).</summary>
    [HttpGet("usuarios")]
    public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        => Ok(await _context.Usuarios.Include(u => u.Rol).ToListAsync());

    /// <summary>Obtiene un usuario por ID.</summary>
    [HttpGet("usuarios/{id}")]
    public async Task<ActionResult<Usuario>> GetUsuario(int id)
    {
        var u = await _context.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Id == id);
        return u is null ? NotFound() : Ok(u);
    }

    /// <summary>Crea un nuevo usuario.</summary>
    [HttpPost("usuarios")]
    public async Task<ActionResult<Usuario>> PostUsuario(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetUsuario), new { id = usuario.Id }, usuario);
    }

    /// <summary>Actualiza parcialmente un usuario.</summary>
    [HttpPatch("usuarios/{id}")]
    public async Task<IActionResult> PatchUsuario(int id, Usuario usuario)
    {
        if (id != usuario.Id) return BadRequest();
        _context.Entry(usuario).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Elimina un usuario.</summary>
    [HttpDelete("usuarios/{id}")]
    public async Task<IActionResult> DeleteUsuario(int id)
    {
        var u = await _context.Usuarios.FindAsync(id);
        if (u is null) return NotFound();
        _context.Usuarios.Remove(u);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // ════════════════════════════════════════════════════════════════════════
    // PRODUCTOS
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>Obtiene todos los productos activos.</summary>
    [HttpGet("productos")]
    public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        => Ok(await _context.Productos.Include(p => p.Categoria).Where(p => p.EstaActivo).ToListAsync());

    /// <summary>Obtiene un producto por ID.</summary>
    [HttpGet("productos/{id}")]
    public async Task<ActionResult<Producto>> GetProducto(int id)
    {
        var p = await _context.Productos.Include(p => p.Categoria).FirstOrDefaultAsync(p => p.Id == id);
        return p is null ? NotFound() : Ok(p);
    }

    /// <summary>Crea un nuevo producto.</summary>
    [HttpPost("productos")]
    public async Task<ActionResult<Producto>> PostProducto(Producto producto)
    {
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetProducto), new { id = producto.Id }, producto);
    }

    /// <summary>Actualiza parcialmente un producto (precio, stock, estado…).</summary>
    [HttpPatch("productos/{id}")]
    public async Task<IActionResult> PatchProducto(int id, Producto producto)
    {
        if (id != producto.Id) return BadRequest();
        _context.Entry(producto).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Desactiva (soft-delete) un producto.</summary>
    [HttpDelete("productos/{id}")]
    public async Task<IActionResult> DeleteProducto(int id)
    {
        var p = await _context.Productos.FindAsync(id);
        if (p is null) return NotFound();
        p.EstaActivo = false;          // soft-delete
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // ════════════════════════════════════════════════════════════════════════
    // PEDIDOS
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>Obtiene todos los pedidos con sus detalles.</summary>
    [HttpGet("pedidos")]
    public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
        => Ok(await _context.Pedidos.Include(p => p.Detalles).Include(p => p.Usuario).ToListAsync());

    /// <summary>Obtiene un pedido por ID.</summary>
    [HttpGet("pedidos/{id}")]
    public async Task<ActionResult<Pedido>> GetPedido(int id)
    {
        var p = await _context.Pedidos
            .Include(p => p.Detalles).ThenInclude(d => d.Producto)
            .Include(p => p.Usuario)
            .FirstOrDefaultAsync(p => p.Id == id);
        return p is null ? NotFound() : Ok(p);
    }

    /// <summary>Crea un nuevo pedido.</summary>
    [HttpPost("pedidos")]
    public async Task<ActionResult<Pedido>> PostPedido(Pedido pedido)
    {
        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetPedido), new { id = pedido.Id }, pedido);
    }

    /// <summary>Actualiza el estado de un pedido.</summary>
    [HttpPatch("pedidos/{id}")]
    public async Task<IActionResult> PatchPedido(int id, Pedido pedido)
    {
        if (id != pedido.Id) return BadRequest();
        _context.Entry(pedido).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Cancela (elimina) un pedido.</summary>
    [HttpDelete("pedidos/{id}")]
    public async Task<IActionResult> DeletePedido(int id)
    {
        var p = await _context.Pedidos.FindAsync(id);
        if (p is null) return NotFound();
        _context.Pedidos.Remove(p);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // ════════════════════════════════════════════════════════════════════════
    // DETALLE PEDIDOS
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>Obtiene todos los detalles de pedidos.</summary>
    [HttpGet("detalle-pedidos")]
    public async Task<ActionResult<IEnumerable<DetallePedido>>> GetDetallePedidos()
        => Ok(await _context.DetallePedidos.Include(d => d.Producto).ToListAsync());

    /// <summary>Obtiene un detalle de pedido por ID.</summary>
    [HttpGet("detalle-pedidos/{id}")]
    public async Task<ActionResult<DetallePedido>> GetDetallePedido(int id)
    {
        var d = await _context.DetallePedidos.Include(d => d.Producto).FirstOrDefaultAsync(d => d.Id == id);
        return d is null ? NotFound() : Ok(d);
    }

    /// <summary>Agrega un detalle a un pedido.</summary>
    [HttpPost("detalle-pedidos")]
    public async Task<ActionResult<DetallePedido>> PostDetallePedido(DetallePedido detalle)
    {
        _context.DetallePedidos.Add(detalle);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetDetallePedido), new { id = detalle.Id }, detalle);
    }

    /// <summary>Actualiza cantidad o precio de un detalle.</summary>
    [HttpPatch("detalle-pedidos/{id}")]
    public async Task<IActionResult> PatchDetallePedido(int id, DetallePedido detalle)
    {
        if (id != detalle.Id) return BadRequest();
        _context.Entry(detalle).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Elimina un detalle de pedido.</summary>
    [HttpDelete("detalle-pedidos/{id}")]
    public async Task<IActionResult> DeleteDetallePedido(int id)
    {
        var d = await _context.DetallePedidos.FindAsync(id);
        if (d is null) return NotFound();
        _context.DetallePedidos.Remove(d);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // ════════════════════════════════════════════════════════════════════════
    // PAGOS
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>Obtiene todos los pagos.</summary>
    [HttpGet("pagos")]
    public async Task<ActionResult<IEnumerable<Pago>>> GetPagos()
        => Ok(await _context.Pagos.ToListAsync());

    /// <summary>Obtiene un pago por ID.</summary>
    [HttpGet("pagos/{id}")]
    public async Task<ActionResult<Pago>> GetPago(int id)
    {
        var p = await _context.Pagos.FindAsync(id);
        return p is null ? NotFound() : Ok(p);
    }

    /// <summary>Registra un nuevo pago.</summary>
    [HttpPost("pagos")]
    public async Task<ActionResult<Pago>> PostPago(Pago pago)
    {
        _context.Pagos.Add(pago);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetPago), new { id = pago.Id }, pago);
    }

    /// <summary>Actualiza el estado de un pago.</summary>
    [HttpPatch("pagos/{id}")]
    public async Task<IActionResult> PatchPago(int id, Pago pago)
    {
        if (id != pago.Id) return BadRequest();
        _context.Entry(pago).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Elimina un pago.</summary>
    [HttpDelete("pagos/{id}")]
    public async Task<IActionResult> DeletePago(int id)
    {
        var p = await _context.Pagos.FindAsync(id);
        if (p is null) return NotFound();
        _context.Pagos.Remove(p);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // ════════════════════════════════════════════════════════════════════════
    // HISTORIAL BENEFICIOS SENA
    // ════════════════════════════════════════════════════════════════════════

    /// <summary>Obtiene el historial de canjes de beneficios SENA.</summary>
    [HttpGet("historial-beneficios")]
    public async Task<ActionResult<IEnumerable<HistorialBeneficioSena>>> GetHistorialBeneficios()
        => Ok(await _context.HistorialBeneficiosSena.Include(h => h.Usuario).ToListAsync());

    /// <summary>Obtiene un registro del historial por ID.</summary>
    [HttpGet("historial-beneficios/{id}")]
    public async Task<ActionResult<HistorialBeneficioSena>> GetHistorialBeneficio(int id)
    {
        var h = await _context.HistorialBeneficiosSena.Include(h => h.Usuario).FirstOrDefaultAsync(h => h.Id == id);
        return h is null ? NotFound() : Ok(h);
    }

    /// <summary>Registra un nuevo canje de beneficio SENA.</summary>
    [HttpPost("historial-beneficios")]
    public async Task<ActionResult<HistorialBeneficioSena>> PostHistorialBeneficio(HistorialBeneficioSena historial)
    {
        // Verifica que el usuario sea beneficiario antes de registrar
        if (!_servicio.EsBeneficiarioSena(historial.UsuarioId))
            return BadRequest(new { mensaje = "El usuario no tiene el beneficio SENA activo." });

        _context.HistorialBeneficiosSena.Add(historial);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetHistorialBeneficio), new { id = historial.Id }, historial);
    }

    /// <summary>Actualiza el estado de un canje (Aprobado / Rechazado).</summary>
    [HttpPatch("historial-beneficios/{id}")]
    public async Task<IActionResult> PatchHistorialBeneficio(int id, HistorialBeneficioSena historial)
    {
        if (id != historial.Id) return BadRequest();
        _context.Entry(historial).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    /// <summary>Elimina un registro del historial de beneficios.</summary>
    [HttpDelete("historial-beneficios/{id}")]
    public async Task<IActionResult> DeleteHistorialBeneficio(int id)
    {
        var h = await _context.HistorialBeneficiosSena.FindAsync(id);
        if (h is null) return NotFound();
        _context.HistorialBeneficiosSena.Remove(h);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}

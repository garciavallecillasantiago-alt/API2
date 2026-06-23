namespace FoodPassAPI.Context;

/// <summary>
/// Clase auxiliar para lógica de negocio compartida entre controladores.
/// </summary>
public class Servicio
{
    private readonly ModelContext _context;

    public Servicio(ModelContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Verifica si un usuario tiene el beneficio SENA activo.
    /// </summary>
    public bool EsBeneficiarioSena(int usuarioId)
    {
        var usuario = _context.Usuarios.Find(usuarioId);
        return usuario?.EsBeneficiarioSena == true;
    }

    /// <summary>
    /// Calcula el total de un pedido sumando sus detalles.
    /// </summary>
    public decimal CalcularTotalPedido(int pedidoId)
    {
        return _context.DetallePedidos
            .Where(d => d.PedidoId == pedidoId)
            .Sum(d => d.Subtotal);
    }
}

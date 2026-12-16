namespace StockMaster.Application.DTOs;

// Resumen de un pedido para los listados, sin exponer la entidad de dominio.
public class RespuestaPedidoDTO
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public DateTime FechaPedido { get; set; }
    public decimal Total { get; set; }
    public string MetodoPago { get; set; } = string.Empty;
}

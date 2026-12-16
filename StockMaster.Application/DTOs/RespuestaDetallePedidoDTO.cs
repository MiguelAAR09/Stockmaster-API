namespace StockMaster.Application.DTOs;

// Una línea del pedido. PrecioUnitario es el precio al momento de la compra, no el actual del producto.
public class RespuestaDetallePedidoDTO
{
    public int ProductoId { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

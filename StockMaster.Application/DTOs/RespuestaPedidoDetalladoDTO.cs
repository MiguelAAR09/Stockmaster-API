namespace StockMaster.Application.DTOs;

// Pedido completo con sus líneas: se devuelve al crearlo y al consultarlo por ID.
public class RespuestaPedidoDetalladoDTO : RespuestaPedidoDTO
{
    public List<RespuestaDetallePedidoDTO> Detalles { get; set; } = new();
}

namespace StockMaster.Application.CasosDeUso.Pedidos;

using StockMaster.Domain;
using StockMaster.Application.DTOs;

// Conversión de Pedido (dominio) a los DTOs de respuesta, compartida por los casos de uso de pedidos.
internal static class PedidoMapper
{
    public static RespuestaPedidoDTO ADto(Pedido pedido)
    {
        return new RespuestaPedidoDTO
        {
            Id = pedido.Id,
            ClienteId = pedido.ClienteId,
            FechaPedido = pedido.FechaPedido,
            Total = pedido.Total,
            MetodoPago = pedido.MetodoPago.ToString()
        };
    }

    // Requiere que Detalles y el Producto de cada detalle estén cargados
    public static RespuestaPedidoDetalladoDTO ADtoDetallado(Pedido pedido)
    {
        return new RespuestaPedidoDetalladoDTO
        {
            Id = pedido.Id,
            ClienteId = pedido.ClienteId,
            FechaPedido = pedido.FechaPedido,
            Total = pedido.Total,
            MetodoPago = pedido.MetodoPago.ToString(),
            Detalles = pedido.Detalles
                .Select(d => new RespuestaDetallePedidoDTO
                {
                    ProductoId = d.ProductoId,
                    NombreProducto = d.Producto?.Nombre ?? string.Empty,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Subtotal = d.PrecioUnitario * d.Cantidad
                })
                .ToList()
        };
    }
}

namespace StockMaster.Application.DTOs;

using StockMaster.Domain;

// El cliente no viaja en el body: se deduce del token del usuario autenticado.
public class CrearPedidoDTO
{
    // Nullable para distinguir "no enviado" de Efectivo (valor 0 del enum)
    public MetodoPago? MetodoPago { get; set; }
    public List<CrearDetallePedidoDTO> Detalles { get; set; } = new();
}

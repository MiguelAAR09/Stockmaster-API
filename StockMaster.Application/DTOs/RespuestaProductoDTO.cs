namespace StockMaster.Application.DTOs;

// Datos de un producto que se devuelven al crearlo o editarlo, sin exponer la entidad de dominio.
public class RespuestaProductoDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public int Stock { get; set; }
    public int StockMinimo { get; set; }
}

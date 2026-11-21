namespace StockMaster.Application.DTOs;

using StockMaster.Domain;

public class EditarDetalleProductoDTO
{
    public string Nombre { get; set; } = string.Empty;
    public CategoriaProducto Categoria { get; set; }
    public decimal PrecioUnitario { get; set; }
    public int StockMinimo { get; set; }
}

namespace StockMaster.Domain;

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public CategoriaProducto Categoria { get; set; }


    public decimal PrecioUnitario { get; set; }
    public int Stock { get; set; }
    public int StockMinimo { get; set; }
    public bool Activo { get; set; } = true;

    public List<Alerta> Alertas { get; set; } = new List<Alerta>();

    public bool TieneStockBajo()
    {
        return Stock < StockMinimo;
    }

    public Alerta? CrearAlertaPorStockBajo()
    {
        if (!TieneStockBajo())
        {
            return null;
        }

        return new Alerta
        {
            ProductoId = Id,
            Descripcion = $"Alerta: El stock de '{Nombre}' bajó a {Stock} unidades.",
            Fecha = DateTime.UtcNow,
            Estado = EstadoAlerta.Pendiente
        };
    }
}


public enum CategoriaProducto
{
    Tecnologia,
    Hogar,
    Moda,
    Alimentos,
    Entretenimiento
}
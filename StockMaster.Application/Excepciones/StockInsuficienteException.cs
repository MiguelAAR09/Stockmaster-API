namespace StockMaster.Application.Excepciones;

// La cantidad pedida de un producto supera su stock actual (se responde con 409 Conflict).
public class StockInsuficienteException : Exception
{
    public int ProductoId { get; }
    public string NombreProducto { get; }
    public long CantidadSolicitada { get; }
    public int StockDisponible { get; }

    public StockInsuficienteException(int productoId, string nombreProducto, long cantidadSolicitada, int stockDisponible)
        : base($"No hay suficiente stock para '{nombreProducto}'. Disponible: {stockDisponible}, solicitado: {cantidadSolicitada}.")
    {
        ProductoId = productoId;
        NombreProducto = nombreProducto;
        CantidadSolicitada = cantidadSolicitada;
        StockDisponible = stockDisponible;
    }
}

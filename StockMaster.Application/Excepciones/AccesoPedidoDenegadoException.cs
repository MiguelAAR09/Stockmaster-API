namespace StockMaster.Application.Excepciones;

// El pedido existe pero no pertenece al cliente autenticado (se responde con 403 Forbidden).
// El mensaje es genérico a propósito: no revela datos del pedido ajeno.
public class AccesoPedidoDenegadoException : Exception
{
    public AccesoPedidoDenegadoException()
        : base("No tienes permiso para acceder a este pedido.")
    {
    }
}

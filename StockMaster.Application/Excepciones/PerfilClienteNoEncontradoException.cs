namespace StockMaster.Application.Excepciones;

// El token es válido pero la cuenta no tiene un Cliente asociado,
// así que no puede operar como cliente (se responde con 403 Forbidden).
public class PerfilClienteNoEncontradoException : Exception
{
    public PerfilClienteNoEncontradoException()
        : base("La cuenta autenticada no tiene un perfil de cliente asociado.")
    {
    }
}

namespace StockMaster.Application.CasosDeUso.Pedidos;

using StockMaster.Domain;
using StockMaster.Application.Interfaces;
using StockMaster.Application.Excepciones;

// El token trae el UsuarioId, no el ClienteId: aquí se resuelve el Cliente de ese usuario.
internal static class ClienteAutenticado
{
    public static async Task<Cliente> ObtenerAsync(IUnitOfWork unitOfWork, int usuarioId)
    {
        var cliente = await unitOfWork.Clientes.ObtenerClientePorUsuarioIdAsync(usuarioId);
        if (cliente == null)
        {
            throw new PerfilClienteNoEncontradoException();
        }

        return cliente;
    }
}

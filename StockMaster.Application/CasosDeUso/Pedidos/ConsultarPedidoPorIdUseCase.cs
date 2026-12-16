namespace StockMaster.Application.CasosDeUso.Pedidos;

using StockMaster.Domain;
using StockMaster.Application.Interfaces;
using StockMaster.Application.DTOs;
using StockMaster.Application.Excepciones;

// Un pedido con sus detalles. El administrador ve cualquiera; el cliente solo los suyos.
public class ConsultarPedidoPorIdUseCase
{
    private readonly IUnitOfWork _unitOfWork;

    public ConsultarPedidoPorIdUseCase(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // usuarioId y rol vienen del token del usuario autenticado
    public async Task<RespuestaPedidoDetalladoDTO> EjecutarAsync(int pedidoId, int usuarioId, RolUsuario rol)
    {
        var pedido = await _unitOfWork.Pedidos.ObtenerPedidoConDetallesPorIdAsync(pedidoId);
        if (pedido == null)
        {
            throw new KeyNotFoundException($"No existe un pedido con el ID {pedidoId}.");
        }

        if (rol != RolUsuario.Administrador)
        {
            // 403 y no 404 para pedidos ajenos: los IDs son incrementales y ya enumerables
            var cliente = await ClienteAutenticado.ObtenerAsync(_unitOfWork, usuarioId);
            if (pedido.ClienteId != cliente.Id)
            {
                throw new AccesoPedidoDenegadoException();
            }
        }

        return PedidoMapper.ADtoDetallado(pedido);
    }
}

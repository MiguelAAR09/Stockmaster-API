namespace StockMaster.Application.CasosDeUso.Pedidos;

using StockMaster.Application.Interfaces;
using StockMaster.Application.DTOs;

// Pedidos del cliente autenticado, del más reciente al más antiguo.
public class ConsultarMisPedidosUseCase
{
    private readonly IUnitOfWork _unitOfWork;

    public ConsultarMisPedidosUseCase(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<RespuestaPedidoDTO>> EjecutarAsync(int usuarioId)
    {
        var cliente = await ClienteAutenticado.ObtenerAsync(_unitOfWork, usuarioId);

        var pedidos = await _unitOfWork.Pedidos.ObtenerPedidosPorClienteIdAsync(cliente.Id);
        return pedidos.Select(PedidoMapper.ADto).ToList();
    }
}

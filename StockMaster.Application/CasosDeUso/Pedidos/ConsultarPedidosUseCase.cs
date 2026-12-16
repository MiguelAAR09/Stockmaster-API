namespace StockMaster.Application.CasosDeUso.Pedidos;

using StockMaster.Application.Interfaces;
using StockMaster.Application.DTOs;

// Todos los pedidos del sistema (uso de administrador), del más reciente al más antiguo.
public class ConsultarPedidosUseCase
{
    private readonly IUnitOfWork _unitOfWork;

    public ConsultarPedidosUseCase(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<RespuestaPedidoDTO>> EjecutarAsync()
    {
        var pedidos = await _unitOfWork.Pedidos.ObtenerTodosAsync();
        return pedidos.Select(PedidoMapper.ADto).ToList();
    }
}

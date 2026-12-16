namespace StockMaster.Application.CasosDeUso.Pedidos;

using StockMaster.Application.Interfaces;
using StockMaster.Application.DTOs;

// Pedidos de un cliente concreto (uso de administrador).
public class ConsultarPedidosPorClienteUseCase
{
    private readonly IUnitOfWork _unitOfWork;

    public ConsultarPedidosPorClienteUseCase(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<RespuestaPedidoDTO>> EjecutarAsync(int clienteId)
    {
        // Cliente inexistente (404) es distinto de cliente sin pedidos (lista vacía)
        var cliente = await _unitOfWork.Clientes.ObtenerClientePorIdAsync(clienteId);
        if (cliente == null)
        {
            throw new KeyNotFoundException($"No existe un cliente con el ID {clienteId}.");
        }

        var pedidos = await _unitOfWork.Pedidos.ObtenerPedidosPorClienteIdAsync(clienteId);
        return pedidos.Select(PedidoMapper.ADto).ToList();
    }
}

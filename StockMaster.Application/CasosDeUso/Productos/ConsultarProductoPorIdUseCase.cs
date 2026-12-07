namespace StockMaster.Application.CasosDeUso.Productos;

using StockMaster.Application.Interfaces;
using StockMaster.Application.DTOs;

public class ConsultarProductoPorIdUseCase
{
    private readonly IUnitOfWork _unitOfWork;

    public ConsultarProductoPorIdUseCase(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<RespuestaProductoDTO> EjecutarAsync(int id)
    {
        // El filtro global excluye inactivos: un producto desactivado se trata como inexistente
        var producto = await _unitOfWork.Productos.ObtenerPorIdAsync(id);
        if (producto == null)
        {
            throw new KeyNotFoundException($"No existe un producto con el ID {id}.");
        }

        return new RespuestaProductoDTO
        {
            Id = producto.Id,
            Nombre = producto.Nombre,
            Categoria = producto.Categoria.ToString(),
            PrecioUnitario = producto.PrecioUnitario,
            Stock = producto.Stock,
            StockMinimo = producto.StockMinimo
        };
    }
}

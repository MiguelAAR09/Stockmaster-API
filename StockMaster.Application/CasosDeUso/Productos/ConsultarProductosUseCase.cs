namespace StockMaster.Application.CasosDeUso.Productos;

using StockMaster.Application.Interfaces;
using StockMaster.Application.DTOs;

public class ConsultarProductosUseCase
{
    private readonly IUnitOfWork _unitOfWork;

    public ConsultarProductosUseCase(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<RespuestaProductoDTO>> EjecutarAsync()
    {
        var productos = await _unitOfWork.Productos.ObtenerTodosAsync();

        return productos.Select(p => new RespuestaProductoDTO
        {
            Id = p.Id,
            Nombre = p.Nombre,
            Categoria = p.Categoria.ToString(),
            PrecioUnitario = p.PrecioUnitario,
            Stock = p.Stock,
            StockMinimo = p.StockMinimo
        }).ToList();
    }
}
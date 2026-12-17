namespace StockMaster.Application.CasosDeUso.Alertas;

using StockMaster.Domain;
using StockMaster.Application.Interfaces;
using StockMaster.Application.DTOs;

public class ConsultarRegistroAlertasUseCase
{
    private readonly IUnitOfWork _unitOfWork;

    public ConsultarRegistroAlertasUseCase(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<AlertaProductoDTO>> EjecutarAsync()
    {
        // 1. Obtener las alertas con su producto ya cargado (el Include lo hace el repositorio)
        var alertas = await _unitOfWork.Alertas.ObtenerTodasLasAlertasConProductoAsync();

        // 2. Mapear. Sin texto de respaldo: el repositorio garantiza el Producto, y si dejara de
        // cargarlo es mejor fallar de forma visible que devolver un nombre falso.
        // ToList para que el mapeo (y un posible fallo) ocurra aquí y no al serializar la respuesta.
        return alertas.Select(a => new AlertaProductoDTO
        {
            AlertaId = a.Id,
            ProductoId = a.ProductoId,
            NombreProducto = a.Producto!.Nombre,
            TipoAlerta = a.Descripcion,
            FechaGeneracion = a.Fecha,
            Estado = a.Estado.ToString(),
        }).ToList();
    }
}
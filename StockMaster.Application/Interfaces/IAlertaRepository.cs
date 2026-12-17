namespace StockMaster.Application.Interfaces;

using StockMaster.Domain;
public interface IAlertaRepository
{
    Task<Alerta?> ObtenerAlertaPorIdAsync(int id);
    // Trae cada alerta con su Producto cargado. Solo alertas de productos activos (filtro global).
    Task<IEnumerable<Alerta>> ObtenerTodasLasAlertasConProductoAsync();
    Task AgregarAlertaAsync(Alerta alerta);
    Task ActualizarAlertaAsync(Alerta alerta);
    Task<IEnumerable<Alerta>> ObtenerAlertasPorProductoIdAsync(int id);

}
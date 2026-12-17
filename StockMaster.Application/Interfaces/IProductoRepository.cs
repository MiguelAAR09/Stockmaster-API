namespace StockMaster.Application.Interfaces;

using StockMaster.Domain;

// Contrato de borrado lógico: todas las consultas devuelven solo productos activos.
// Un producto inactivo se comporta como inexistente (ObtenerPorIdAsync y ObtenerPorNombreAsync
// devuelven null). Lo garantiza el filtro global de la infraestructura, no cada caso de uso:
// los casos de uso no deben volver a comprobar Producto.Activo.
public interface IProductoRepository
{
    Task<Producto?> ObtenerPorIdAsync(int id);
    Task<Producto?> ObtenerPorNombreAsync(string nombre);
    Task<IEnumerable<Producto>> ObtenerTodosAsync();
    Task AgregarAsync(Producto producto);
    Task ActualizarAsync(Producto producto);

    Task<IEnumerable<Producto>> ObtenerProductosConBajoStockAsync();
}
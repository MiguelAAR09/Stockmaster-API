using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockMaster.Application.CasosDeUso.Productos;
using StockMaster.Application.DTOs;
using StockMaster.Application.Excepciones;
using StockMaster.Domain;

namespace StockMaster.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private const string RolAdministrador = nameof(RolUsuario.Administrador);

    private readonly CrearProductoUseCase _crearProductoUseCase;
    private readonly ConsultarProductosUseCase _consultarProductosUseCase;
    private readonly ConsultarProductoPorIdUseCase _consultarProductoPorIdUseCase;
    private readonly EditarDetalleProductoUseCase _editarDetalleProductoUseCase;
    private readonly DesactivarProductoUseCase _desactivarProductoUseCase;

    public ProductosController(
        CrearProductoUseCase crearProductoUseCase,
        ConsultarProductosUseCase consultarProductosUseCase,
        ConsultarProductoPorIdUseCase consultarProductoPorIdUseCase,
        EditarDetalleProductoUseCase editarDetalleProductoUseCase,
        DesactivarProductoUseCase desactivarProductoUseCase)
    {
        _crearProductoUseCase = crearProductoUseCase;
        _consultarProductosUseCase = consultarProductosUseCase;
        _consultarProductoPorIdUseCase = consultarProductoPorIdUseCase;
        _editarDetalleProductoUseCase = editarDetalleProductoUseCase;
        _desactivarProductoUseCase = desactivarProductoUseCase;
    }

    // Crea un producto nuevo. Solo administradores.
    [HttpPost]
    [Authorize(Roles = RolAdministrador)]
    [ProducesResponseType(typeof(RespuestaProductoDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Crear([FromBody] ProductoDTO dto)
    {
        try
        {
            var producto = await _crearProductoUseCase.EjecutarAsync(dto);
            return CreatedAtAction(nameof(ConsultarPorId), new { id = producto.Id }, producto);
        }
        catch (ArgumentException ex)
        {
            // Datos faltantes o inválidos (nombre vacío, precio <= 0, stock negativo, nombre duplicado)
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
    }

    // Lista todos los productos activos. Acceso público.
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<RespuestaProductoDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ConsultarTodos()
    {
        var productos = await _consultarProductosUseCase.EjecutarAsync();
        return Ok(productos);
    }

    // Consulta un producto activo por su ID. Acceso público.
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RespuestaProductoDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConsultarPorId(int id)
    {
        try
        {
            var producto = await _consultarProductoPorIdUseCase.EjecutarAsync(id);
            return Ok(producto);
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound);
        }
    }

    // Edita los detalles de un producto. Solo administradores.
    [HttpPut("{id:int}")]
    [Authorize(Roles = RolAdministrador)]
    [ProducesResponseType(typeof(RespuestaProductoDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Editar(int id, [FromBody] ProductoDTO dto)
    {
        try
        {
            var producto = await _editarDetalleProductoUseCase.EjecutarAsync(id, dto);
            return Ok(producto);
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound);
        }
        catch (ArgumentException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
        catch (ConflictoConcurrenciaException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    // Desactiva un producto (borrado lógico). Solo administradores.
    [HttpPatch("{id:int}/desactivar")]
    [Authorize(Roles = RolAdministrador)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Desactivar(int id)
    {
        try
        {
            await _desactivarProductoUseCase.EjecutarAsync(id);
            return Ok(new { mensaje = $"El producto con ID {id} fue desactivado." });
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound);
        }
        catch (ConflictoConcurrenciaException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }
}

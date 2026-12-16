using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockMaster.Application.CasosDeUso.Pedidos;
using StockMaster.Application.DTOs;
using StockMaster.Application.Excepciones;
using StockMaster.Domain;

namespace StockMaster.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PedidosController : ControllerBase
{
    private const string RolCliente = nameof(RolUsuario.Cliente);
    private const string RolAdministrador = nameof(RolUsuario.Administrador);

    private readonly CrearPedidoUseCase _crearPedidoUseCase;
    private readonly ConsultarMisPedidosUseCase _consultarMisPedidosUseCase;
    private readonly ConsultarPedidoPorIdUseCase _consultarPedidoPorIdUseCase;
    private readonly ConsultarPedidosUseCase _consultarPedidosUseCase;
    private readonly ConsultarPedidosPorClienteUseCase _consultarPedidosPorClienteUseCase;

    public PedidosController(
        CrearPedidoUseCase crearPedidoUseCase,
        ConsultarMisPedidosUseCase consultarMisPedidosUseCase,
        ConsultarPedidoPorIdUseCase consultarPedidoPorIdUseCase,
        ConsultarPedidosUseCase consultarPedidosUseCase,
        ConsultarPedidosPorClienteUseCase consultarPedidosPorClienteUseCase)
    {
        _crearPedidoUseCase = crearPedidoUseCase;
        _consultarMisPedidosUseCase = consultarMisPedidosUseCase;
        _consultarPedidoPorIdUseCase = consultarPedidoPorIdUseCase;
        _consultarPedidosUseCase = consultarPedidosUseCase;
        _consultarPedidosPorClienteUseCase = consultarPedidosPorClienteUseCase;
    }

    // Crea un pedido para el cliente autenticado. Solo clientes.
    [HttpPost]
    [Authorize(Roles = RolCliente)]
    [ProducesResponseType(typeof(RespuestaPedidoDetalladoDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear([FromBody] CrearPedidoDTO dto)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return TokenMalFormado();
        }

        try
        {
            var pedido = await _crearPedidoUseCase.EjecutarAsync(dto, usuarioId);
            return CreatedAtAction(nameof(ConsultarPorId), new { id = pedido.Id }, pedido);
        }
        catch (ArgumentException ex)
        {
            // Sin productos, cantidad <= 0, método de pago inválido, producto inexistente o inactivo
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }
        catch (PerfilClienteNoEncontradoException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status403Forbidden);
        }
        catch (StockInsuficienteException ex)
        {
            var problema = ProblemDetailsFactory.CreateProblemDetails(
                HttpContext, statusCode: StatusCodes.Status409Conflict, detail: ex.Message);
            problema.Extensions["productoId"] = ex.ProductoId;
            problema.Extensions["cantidadSolicitada"] = ex.CantidadSolicitada;
            problema.Extensions["stockDisponible"] = ex.StockDisponible;
            return Conflict(problema);
        }
        catch (ConflictoConcurrenciaException ex)
        {
            // Otro pedido cambió el stock de alguno de los productos: se puede reintentar
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    // Lista los pedidos del cliente autenticado. Solo clientes.
    [HttpGet("mis-pedidos")]
    [Authorize(Roles = RolCliente)]
    [ProducesResponseType(typeof(IEnumerable<RespuestaPedidoDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarMisPedidos()
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return TokenMalFormado();
        }

        try
        {
            var pedidos = await _consultarMisPedidosUseCase.EjecutarAsync(usuarioId);
            return Ok(pedidos);
        }
        catch (PerfilClienteNoEncontradoException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status403Forbidden);
        }
    }

    // Consulta un pedido con sus detalles. El cliente solo puede ver los suyos; el administrador, cualquiera.
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RespuestaPedidoDetalladoDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConsultarPorId(int id)
    {
        if (!TryObtenerUsuarioId(out var usuarioId) || !TryObtenerRol(out var rol))
        {
            return TokenMalFormado();
        }

        try
        {
            var pedido = await _consultarPedidoPorIdUseCase.EjecutarAsync(id, usuarioId, rol);
            return Ok(pedido);
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound);
        }
        catch (AccesoPedidoDenegadoException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status403Forbidden);
        }
        catch (PerfilClienteNoEncontradoException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status403Forbidden);
        }
    }

    // Lista todos los pedidos. Solo administradores.
    [HttpGet]
    [Authorize(Roles = RolAdministrador)]
    [ProducesResponseType(typeof(IEnumerable<RespuestaPedidoDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarTodos()
    {
        var pedidos = await _consultarPedidosUseCase.EjecutarAsync();
        return Ok(pedidos);
    }

    // Lista los pedidos de un cliente. Solo administradores.
    [HttpGet("cliente/{clienteId:int}")]
    [Authorize(Roles = RolAdministrador)]
    [ProducesResponseType(typeof(IEnumerable<RespuestaPedidoDTO>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConsultarPorCliente(int clienteId)
    {
        try
        {
            var pedidos = await _consultarPedidosPorClienteUseCase.EjecutarAsync(clienteId);
            return Ok(pedidos);
        }
        catch (KeyNotFoundException ex)
        {
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status404NotFound);
        }
    }

    // El UsuarioId viaja en el claim NameIdentifier del token
    private bool TryObtenerUsuarioId(out int usuarioId)
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out usuarioId) && usuarioId > 0;
    }

    private bool TryObtenerRol(out RolUsuario rol)
    {
        var valor = User.FindFirstValue(ClaimTypes.Role);
        // Solo nombres del enum: se rechazan números ("1") que Enum.TryParse aceptaría
        return Enum.TryParse(valor, ignoreCase: false, out rol)
            && Enum.IsDefined(rol)
            && !int.TryParse(valor, out _);
    }

    // Claim vacío o inválido = token mal formado (401), distinto de "usuario sin perfil de cliente" (403)
    private ObjectResult TokenMalFormado()
    {
        return Problem(
            detail: "El token no contiene una identidad de usuario válida.",
            statusCode: StatusCodes.Status401Unauthorized);
    }
}

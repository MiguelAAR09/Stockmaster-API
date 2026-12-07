using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockMaster.Application.CasosDeUso.Autenticacion;
using StockMaster.Application.DTOs;

namespace StockMaster.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly RegistrarClienteUseCase _registrarClienteUseCase;
    private readonly LoginUseCase _loginUseCase;

    public AuthController(RegistrarClienteUseCase registrarClienteUseCase, LoginUseCase loginUseCase)
    {
        _registrarClienteUseCase = registrarClienteUseCase;
        _loginUseCase = loginUseCase;
    }

    
    /// Registra un nuevo cliente junto con su cuenta de usuario.
    
    [HttpPost("registro")]
    [ProducesResponseType(typeof(RespuestaRegistrarUsuarioDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarClienteDTO dto)
    {
        try
        {
            var respuesta = await _registrarClienteUseCase.EjecutarAsync(dto);
            return StatusCode(StatusCodes.Status201Created, respuesta);
        }
        catch (InvalidOperationException ex)
        {
            // El caso de uso lanza esta excepción cuando el correo ya está registrado.
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status409Conflict);
        }
    }

    
    /// Autentica a un usuario y devuelve un token JWT.

    [HttpPost("login")]
    [ProducesResponseType(typeof(RespuestaLoginDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDTO dto)
    {
        try
        {
            var respuesta = await _loginUseCase.EjecutarAsync(dto);
            return Ok(respuesta);
        }
        catch (InvalidOperationException ex)
        {
            // Usuario inexistente, inactivo o contraseña incorrecta.
            return Problem(detail: ex.Message, statusCode: StatusCodes.Status401Unauthorized);
        }
    }
}

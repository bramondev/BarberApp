// BarbeApp.Api/Controllers/AuthController.cs

using Microsoft.AspNetCore.Mvc;
using BarbeApp.Application.Abstractions;
using BarbeApp.Application.DTOs;
using BarbeApp.Application.Validators;
using BarbeApp.Domain.Exceptions;

[ApiController]
[Route("api/v1/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        // Validação usando FluentValidation (deveria estar no Pipeline, mas mostramos aqui)
        var validator = new LoginRequestValidator();
        var validationResult = validator.Validate(request);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }

        var response = await _authService.LoginAsync(request);

        if (!response.IsSuccess)
        {
            return Unauthorized(new { message = response.Message });
        }

        return Ok(response);
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
    {
        try
        {
           

            var response = await _authService.RegisterAsync(request);
            return Ok(response);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "Ocorreu um erro interno durante o registro." });
        }
    }
}
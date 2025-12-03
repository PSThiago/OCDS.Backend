using FluxoCaixa.OCDS.Shared.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using FluxoCaixa.OCDS.Domain.Entities;
using FluxoCaixa.OCDS.Application.DTOs;
using FluentValidation;
using FluxoCaixa.OCDS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace FluxoCaixa.OCDS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService, JwtSettings jwtSettings) : ControllerBase
{
    private readonly JwtSettings _jwtSettings = jwtSettings;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDTO dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (Success, Errors) = await authService.RegisterUserAsync(dto);
        if (!Success)
            return BadRequest(Errors);

        return Ok(new { message = "Usuário registrado com sucesso" });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDTO model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (success, token, errors) = await authService.LoginAsync(model.UserName, model.Password);

        if (!success)
            return Unauthorized(new { message = errors.FirstOrDefault() ?? "Usuário ou senha inválidos." });

        return Ok(new AuthResponseDTO
        {
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes)
        });
    }    
}

using FluxoCaixa.OCDS.Application.DTOs;
using FluxoCaixa.OCDS.Application.Interfaces;
using FluxoCaixa.OCDS.Domain.Entities;
using FluxoCaixa.OCDS.Domain.Interfaces.Repositories;
using FluxoCaixa.OCDS.Shared.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FluxoCaixa.OCDS.Application.Services;

public class AuthService(
    UserManager<IdentityUser> userManager,
    JwtSettings jwtSettings,
    IMemberRepository memberRepository) : IAuthService
{
    public async Task<(bool Success, IEnumerable<string> Errors)> RegisterUserAsync(RegisterRequestDTO dto)
    {
        var existingUser = await userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null)
            return (false, new[] { "Já existe um usuário cadastrado com este e-mail." });

        try
        {
            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

            var member = new Member
            {
                FullName = dto.FullName,
                BirthDate = dto.BirthDate,
                CreatedAt = DateTime.UtcNow,
                Email = normalizedEmail,
                PhoneNumber = dto.PhoneNumber,
                IsActive = true
            };

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                var user = new IdentityUser
                {
                    UserName = normalizedEmail,
                    Email = normalizedEmail,
                    PhoneNumber = dto.PhoneNumber
                };

                var result = await userManager.CreateAsync(user, dto.Password);
                if (!result.Succeeded)
                    return (false, result.Errors.Select(e => e.Description));

                member.IdentityUserId = user.Id;
            }

            await memberRepository.CreateAsync(member);

            return (true, Array.Empty<string>());
        }
        catch
        {
            return (false, new[] { "Ocorreu um erro ao cadastrar o membro." });
        }
    }

    public async Task<(bool Success, string Token, IEnumerable<string> Errors)> LoginAsync(string email, string password)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null || !await userManager.CheckPasswordAsync(user, password))
            return (false, string.Empty, new[] { "Usuário ou senha inválidos." });

        var member = await memberRepository.GetByEmailAsync(email);
        if (member == null)
            return (false, string.Empty, new[] { "Membro não encontrado para o email informado." });

        if (!member.IsActive)
            return (false, string.Empty, new[] { "Usuário inativo. Contate o administrador." });

        return (true, GenerateJwtToken(member), Array.Empty<string>());
    }

    public string GenerateJwtToken(Member member)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, member.IdentityUserId ?? string.Empty),
            new(ClaimTypes.Name, member.FullName),
            new(JwtRegisteredClaimNames.Email, member.Email),
            new("memberId", member.Id.ToString()),
            new("isActive", member.IsActive.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSettings.Issuer,
            audience: jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(jwtSettings.ExpirationMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

}

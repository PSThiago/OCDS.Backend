using FluxoCaixa.OCDS.Application.DTOs;

namespace FluxoCaixa.OCDS.Application.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Success, IEnumerable<string> Errors)> RegisterUserAsync(RegisterRequestDTO dto);
        Task<(bool Success, string Token, IEnumerable<string> Errors)> LoginAsync(string email, string password);

    }
}

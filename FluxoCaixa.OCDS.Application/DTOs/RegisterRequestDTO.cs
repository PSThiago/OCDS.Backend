namespace FluxoCaixa.OCDS.Application.DTOs;

public class RegisterRequestDTO
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Password { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
}

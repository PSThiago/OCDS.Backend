using Microsoft.AspNetCore.Identity;

namespace FluxoCaixa.OCDS.Domain.Entities;

public class Member
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public string? IdentityUserId { get; set; }
    public IdentityUser? IdentityUser { get; set; }
}

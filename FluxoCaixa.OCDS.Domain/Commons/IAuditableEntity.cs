using FluxoCaixa.OCDS.Domain.Interfaces.Commons;

namespace FluxoCaixa.OCDS.Domain.Commons;

public abstract class AuditableEntity : IAuditableEntity
{
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}


using Microsoft.AspNetCore.Http;

namespace FluxoCaixa.OCDS.Application.DTOs;

public class TransactionCreateDTO
{
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    public string Description { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public Guid? MemberId { get; set; }
    public decimal Amount { get; set; }
    public bool IsIncome { get; set; }
    public IFormFile? Comprovante { get; set; }
}
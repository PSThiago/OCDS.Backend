using Microsoft.AspNetCore.Http;

namespace FluxoCaixa.OCDS.Application.DTOs;

public class TransactionUpdateDTO
{
    public Guid TransactionId { get; set; }
    public DateTime? TransactionDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public Guid? MemberId { get; set; }
    public Guid? CategoryId { get; set; }
    public decimal? Amount { get; set; }
    public bool? IsIncome { get; set; }
    public IFormFile? Comprovante { get; set; }
}
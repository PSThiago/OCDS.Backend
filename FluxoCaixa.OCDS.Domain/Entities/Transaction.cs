using FluxoCaixa.OCDS.Domain.Commons;

namespace FluxoCaixa.OCDS.Domain.Entities
{
    public class Transaction : AuditableEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
        public string Description { get; set; } = string.Empty;
        public Category? Category { get; set; }
        public Guid? CategoryId { get; set; }
        public Member? Member { get; set; }
        public Guid? MemberId { get; set; }
        public decimal Amount { get; set; }
        public bool IsIncome { get; set; }
        public bool IsDeleted { get; set; } = false;

        public string? ReceiptUrl { get; set; }
        public string? ReceiptFileName { get; set; }
        public string? ReceiptContentType { get; set; }

        public ICollection<TransactionLog> Logs { get; set; } = [];
    }
}

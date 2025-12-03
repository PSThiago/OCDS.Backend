namespace FluxoCaixa.OCDS.Domain.Entities
{
    public class TransactionLog
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid TransactionId { get; set; }
        public Transaction Transaction { get; set; } = null!;

        public string Action { get; set; } = string.Empty;

        public string ChangedBy { get; set; } = string.Empty;
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
    }

}

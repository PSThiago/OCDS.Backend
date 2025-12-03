using FluxoCaixa.OCDS.Domain.Entities;

namespace FluxoCaixa.OCDS.Domain.Interfaces.Repositories
{
    public interface ITransactionRepository
    {
        Task<IEnumerable<Transaction>?> GetAllAsync(int page, int take);
        Task<Transaction?> GetByIdAsync(Guid id);
        Task<Transaction> CreateAsync(Transaction newTransaction);
        Task<Transaction> UpdateAsync(Transaction updatedTransaction);
    }
}

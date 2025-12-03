using FluxoCaixa.OCDS.Domain.Entities;
using FluxoCaixa.OCDS.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using FluxoCaixa.OCDS.Infrastructure.Data;

namespace FluxoCaixa.OCDS.Application.Repositories
{
    public class TransactionRepository(AppDbContext context) : ITransactionRepository
    {
        async public Task<IEnumerable<Transaction>?> GetAllAsync(int page, int take)
        {
            return await context.Transactions
                .Skip((page - 1) * take)
                .Take(take)
                .Include(t => t.Category)
                .ToListAsync();
        }

        async public Task<Transaction?> GetByIdAsync(Guid id)
        {
            return await context.Transactions
                .Where(t => t.Id == id)
                .Include(t => t.Category)
                .FirstOrDefaultAsync();
        }

        async public Task<Transaction> CreateAsync(Transaction newTransaction)
        {
            context.Transactions.Add(newTransaction);
            await context.SaveChangesAsync();
            return newTransaction;
        }

        async public Task<Transaction> UpdateAsync(Transaction updatedTransaction)
        {
            context.Transactions.Update(updatedTransaction);
            await context.SaveChangesAsync();
            return updatedTransaction;
        }
    }
}

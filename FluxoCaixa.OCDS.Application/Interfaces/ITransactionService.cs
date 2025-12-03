using FluxoCaixa.OCDS.Application.DTOs;

namespace FluxoCaixa.OCDS.Application.Interfaces
{
    public interface ITransactionService
    {
        Task<IEnumerable<TransactionResponseDTO>?> GetAllAsync(int page, int take);
        Task<TransactionResponseDTO?> GetByIdAsync(Guid id);
        Task<TransactionResponseDTO> CreateAsync(TransactionCreateDTO dto, string user);
        Task<TransactionResponseDTO> UpdateAsync(TransactionUpdateDTO dto, string user);
    }
}

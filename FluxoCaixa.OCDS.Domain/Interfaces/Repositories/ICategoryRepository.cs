using FluxoCaixa.OCDS.Domain.Entities;

namespace FluxoCaixa.OCDS.Domain.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAsync(int page, int take);
        Task<Category?> GetByIdAsync(Guid id);
        Task<Category> CreateAsync(Category dto);
        Task<Category> UpdateAsync(Category dto);
    }
}

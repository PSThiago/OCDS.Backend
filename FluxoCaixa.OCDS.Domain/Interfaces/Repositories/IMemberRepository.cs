using FluxoCaixa.OCDS.Domain.Entities;

namespace FluxoCaixa.OCDS.Domain.Interfaces.Repositories
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAsync(int page, int take);
        Task<Member?> GetByIdAsync(Guid id);
        Task<Member?> GetByEmailAsync(string email);
        Task<Member> CreateAsync(Member dto);
        Task<Member> UpdateAsync(Member dto);
    }
}

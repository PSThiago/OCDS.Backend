using FluxoCaixa.OCDS.Domain.Entities;
using FluxoCaixa.OCDS.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using FluxoCaixa.OCDS.Infrastructure.Data;

namespace FluxoCaixa.OCDS.Infrastructure.Repositories
{
    public class MemberRepository(AppDbContext context) : IMemberRepository
    {
        async public Task<Member> CreateAsync(Member newMember)
        {
            context.Members.Add(newMember);
            await context.SaveChangesAsync();
            return newMember;
        }

        async public Task<IEnumerable<Member>> GetAsync(int page, int take)
        {
            return await context.Members
                .Skip((page - 1) * take)
                .Take(take)
                .ToListAsync();
        }

        async public Task<Member?> GetByIdAsync(Guid id)
        {
            return await context.Members.FirstOrDefaultAsync(x => x.Id == id);
        }

        async public Task<Member?> GetByEmailAsync(string email)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();
            return await context.Members.FirstOrDefaultAsync(x => x.Email == normalizedEmail);
        }

        public async Task<Member> UpdateAsync(Member dto)
        {
            context.Members.Update(dto);
            await context.SaveChangesAsync();
            return dto;
        }
    }
}

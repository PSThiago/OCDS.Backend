using FluxoCaixa.OCDS.Domain.Entities;
using FluxoCaixa.OCDS.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using FluxoCaixa.OCDS.Infrastructure.Data;

namespace FluxoCaixa.OCDS.Infrastructure.Repositories
{
    public class CategoryRepository(AppDbContext context) : ICategoryRepository
    {
        async public Task<Category> CreateAsync(Category newCategory)
        {
            context.Categories.Add(newCategory);
            await context.SaveChangesAsync();
            return newCategory;
        }

        async public Task<IEnumerable<Category>> GetAsync(int page, int take)
        {
            return await context.Categories
                .Skip((page - 1) * take)
                .Take(take)
                .ToListAsync();
        }

        async public Task<Category?> GetByIdAsync(Guid id)
        {
            return await context.Categories.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Category> UpdateAsync(Category dto)
        {
            context.Categories.Update(dto);
            await context.SaveChangesAsync();
            return dto;
        }
    }
}

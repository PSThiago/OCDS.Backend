using FluxoCaixa.OCDS.Application.DTOs;
using FluxoCaixa.OCDS.Application.Interfaces;
using FluxoCaixa.OCDS.Domain.Entities;
using FluxoCaixa.OCDS.Domain.Interfaces.Repositories;

namespace FluxoCaixa.OCDS.Application.Services;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    public async Task<IEnumerable<CategoryResponseDTO>?> GetAsync(int page, int take)
    {
        var categories = await categoryRepository.GetAsync(page, take);
        if (categories is null || !categories.Any()) return null;

        return categories.Select(category => new CategoryResponseDTO
        {
            Id = category.Id,
            Title = category.Title
        });
    }

    public async Task<CategoryResponseDTO?> GetByIdAsync(Guid id)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category is null) return null;

        return new CategoryResponseDTO
        {
            Id = category.Id,
            Title = category.Title
        };
    }

    public async Task<CategoryResponseDTO> CreateAsync(CategoryCreateDTO dto)
    {
        var category = new Category
        {
            Title = dto.Title
        };

        await categoryRepository.CreateAsync(category);

        return new CategoryResponseDTO
        {
            Id = category.Id,
            Title = category.Title
        };
    }

    public async Task<CategoryResponseDTO?> UpdateAsync(CategoryUpdateDTO dto)
    {
        var category = await categoryRepository.GetByIdAsync(dto.Id);
        if (category is null)
        {
            return null;
        }

        category.Title = dto.Title;

        await categoryRepository.UpdateAsync(category);

        return new CategoryResponseDTO
        {
            Id = category.Id,
            Title = category.Title
        };
    }
}

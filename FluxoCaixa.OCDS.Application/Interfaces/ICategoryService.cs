using FluxoCaixa.OCDS.Application.DTOs;

namespace FluxoCaixa.OCDS.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponseDTO>?> GetAsync(int page, int take);
        Task<CategoryResponseDTO?> GetByIdAsync(Guid id);
        Task<CategoryResponseDTO> CreateAsync(CategoryCreateDTO dto);
        Task<CategoryResponseDTO?> UpdateAsync(CategoryUpdateDTO dto);
    }
}

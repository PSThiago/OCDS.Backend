using FluentValidation;
using FluxoCaixa.OCDS.Application.DTOs;
using FluxoCaixa.OCDS.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FluxoCaixa.OCDS.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoryController(ICategoryService service, IValidator<CategoryCreateDTO> validator) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryResponseDTO>>> GetCategories(int page = 1, int take = 10)
        {
            var categories = await service.GetAsync(page, take);
            return categories == null ? NotFound() : Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryResponseDTO>> GetCategoryById(Guid id)
        {
            var category = await service.GetByIdAsync(id);
            return category == null ? NotFound() : Ok(category);
        }
     
        [HttpPost]
        public async Task<ActionResult<CategoryResponseDTO>> CreateCategory(CategoryCreateDTO dto)
        {
            var validation = await validator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(validation.Errors);

            var response = await service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetCategoryById), new { id = response.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CategoryResponseDTO>> UpdateCategory(CategoryUpdateDTO dto)
        {
            var validation = await validator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(validation.Errors);

            var response = await service.UpdateAsync(dto);
            return Ok(response);
        }
    }
}
using FluentValidation;
using FluxoCaixa.OCDS.Application.DTOs;

namespace FluxoCaixa.OCDS.Application.Validators.Category;

public class CategoryCreateValidator : AbstractValidator<CategoryCreateDTO>
{
    public CategoryCreateValidator()
    {
        RuleFor(t => t.Title)
            .NotEmpty().WithMessage("O título é obrigatório.")
            .MinimumLength(3).WithMessage("Tamanho do título menor que o tamanho mínimo permitido (3 caracteres).")
            .MaximumLength(20).WithMessage("Tamanho do título excede o tamanho máximo permitido (20 caracteres).");
    }
}

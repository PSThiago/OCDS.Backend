using FluentValidation;
using FluxoCaixa.OCDS.Application.DTOs;

namespace FluxoCaixa.OCDS.Application.Validators.Auth;

public class RegisterRequestValidator : AbstractValidator<RegisterRequestDTO>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("O nome completo é obrigatório")
            .MaximumLength(150).WithMessage("O nome completo deve ter no máximo 150 caracteres");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O e-mail é obrigatório")
            .EmailAddress().WithMessage("Informe um e-mail válido");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("O número de celular é obrigatório")
            .Matches(@"^\+?\d{10,15}$").WithMessage("Informe um número de celular válido, com DDD e código do país opcional");

        RuleFor(x => x.BirthDate)
            .LessThan(DateTime.Today).When(x => x.BirthDate.HasValue)
            .WithMessage("A data de nascimento deve ser anterior à data atual.");

        When(x => !string.IsNullOrWhiteSpace(x.Password), () =>
        {
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("A senha é obrigatória.")
                .MinimumLength(6).WithMessage("A senha deve ter pelo menos 6 caracteres.")
                .Matches("[A-Z]").WithMessage("A senha deve conter pelo menos uma letra maiúscula.")
                .Matches("[a-z]").WithMessage("A senha deve conter pelo menos uma letra minúscula.")
                .Matches("[0-9]").WithMessage("A senha deve conter pelo menos um número.");
        });
    }
}

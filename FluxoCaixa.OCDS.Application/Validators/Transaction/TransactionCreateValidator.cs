using FluentValidation;
using FluxoCaixa.OCDS.Application.DTOs;

namespace FluxoCaixa.OCDS.Application.Validators.Transaction;

public class TransactionCreateValidator : AbstractValidator<TransactionCreateDTO>
{
    private readonly string[] _allowedExtensions = [".pdf", ".jpg", ".jpeg", ".png"];
    private const long _maxFileSize = 5 * 1024 * 1024;

    public TransactionCreateValidator()
    {
        RuleFor(t => t.Description)
            .NotEmpty().WithMessage("A descrição é obrigatória.")
            .MaximumLength(255).WithMessage("A descrição deve ter no máximo 255 caracteres.");

        RuleFor(t => t.Amount)
            .GreaterThan(0).WithMessage("O valor deve ser maior que zero.");

        RuleFor(t => t.TransactionDate)
            .LessThanOrEqualTo(DateTime.UtcNow.AddMinutes(5))
            .WithMessage("A data da transação não pode ser no futuro.");

        When(t => t.Comprovante is not null, () =>
        {
            RuleFor(t => t.Comprovante!.FileName)
                .Must(HaveValidExtension)
                .WithMessage($"O comprovante deve ser um arquivo do tipo: {string.Join(", ", _allowedExtensions)}.");

            RuleFor(t => t.Comprovante!.Length)
                .LessThanOrEqualTo(_maxFileSize)
                .WithMessage($"O comprovante deve ter no máximo {_maxFileSize / 1024 / 1024} MB.");
        });
    }

    private bool HaveValidExtension(string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return _allowedExtensions.Contains(ext);
    }
}

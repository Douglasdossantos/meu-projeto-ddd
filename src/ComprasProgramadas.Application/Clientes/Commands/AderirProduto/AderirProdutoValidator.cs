using FluentValidation;

namespace ComprasProgramadas.Application.Clientes.Commands.AderirProduto;

public sealed class AderirProdutoValidator : AbstractValidator<AderirProdutoCommand>
{
    public AderirProdutoValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MaximumLength(200).WithMessage("Nome deve ter no máximo 200 caracteres.");

        RuleFor(x => x.CPF)
            .NotEmpty().WithMessage("CPF é obrigatório.")
            .Length(11, 14).WithMessage("CPF deve ter entre 11 e 14 caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-mail é obrigatório.")
            .EmailAddress().WithMessage("E-mail inválido.");

        RuleFor(x => x.ValorMensal)
            .GreaterThanOrEqualTo(100m).WithMessage("O valor mensal mínimo é de R$ 100,00.");
    }
}

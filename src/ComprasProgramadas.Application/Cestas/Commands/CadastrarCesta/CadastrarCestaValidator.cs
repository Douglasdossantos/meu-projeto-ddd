using FluentValidation;

namespace ComprasProgramadas.Application.Cestas.Commands.CadastrarCesta;

public sealed class CadastrarCestaValidator : AbstractValidator<CadastrarCestaCommand>
{
    public CadastrarCestaValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome da cesta é obrigatório.");

        RuleFor(x => x.Itens)
            .NotEmpty().WithMessage("A cesta deve conter itens.")
            .Must(i => i.Count == 5).WithMessage("A cesta deve conter exatamente 5 ativos.");

        RuleFor(x => x.Itens)
            .Must(i => Math.Abs(i.Sum(item => item.Percentual) - 100m) <= 0.01m)
            .WithMessage("A soma dos percentuais deve ser exatamente 100%.");

        RuleForEach(x => x.Itens).ChildRules(item =>
        {
            item.RuleFor(i => i.Ticker)
                .NotEmpty().WithMessage("Ticker é obrigatório.");

            item.RuleFor(i => i.Percentual)
                .GreaterThan(0).WithMessage("Percentual deve ser maior que zero.")
                .LessThanOrEqualTo(100).WithMessage("Percentual não pode exceder 100%.");
        });
    }
}

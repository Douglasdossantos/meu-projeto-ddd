using ComprasProgramadas.Application.Cestas.Commands.CadastrarCesta;
using FluentAssertions;
using FluentValidation.TestHelper;
using Xunit;

namespace ComprasProgramadas.Application.Tests.Cestas;

public sealed class CadastrarCestaValidatorTests
{
    private readonly CadastrarCestaValidator _validator = new();

    private static CadastrarCestaCommand CestaValida() => new("Top Five", new List<CestaItemDto>
    {
        new("PETR4", 30m),
        new("VALE3", 25m),
        new("ITUB4", 20m),
        new("BBDC4", 15m),
        new("WEGE3", 10m)
    });

    [Fact]
    public void Validar_ComCestaValida_NaoDeveRetornarErros()
    {
        var result = _validator.TestValidate(CestaValida());
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validar_ComNomeVazio_DeveRetornarErro()
    {
        var command = CestaValida() with { Nome = "" };
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Nome);
    }

    [Fact]
    public void Validar_Com4Itens_DeveRetornarErro()
    {
        var itens = CestaValida().Itens.Take(4).ToList();
        var command = new CadastrarCestaCommand("Top Five", itens);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Itens);
    }

    [Fact]
    public void Validar_ComPercentuaisQueNaoSomam100_DeveRetornarErro()
    {
        var itens = new List<CestaItemDto>
        {
            new("PETR4", 20m),
            new("VALE3", 20m),
            new("ITUB4", 20m),
            new("BBDC4", 20m),
            new("WEGE3", 15m)
        };
        var command = new CadastrarCestaCommand("Top Five", itens);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Itens);
    }
}

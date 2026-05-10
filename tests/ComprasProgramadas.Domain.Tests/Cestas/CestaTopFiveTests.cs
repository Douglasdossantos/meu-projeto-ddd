using ComprasProgramadas.Domain.Cestas;
using ComprasProgramadas.Domain.Shared;
using FluentAssertions;
using Xunit;

namespace ComprasProgramadas.Domain.Tests.Cestas;

public sealed class CestaTopFiveTests
{
    private static IEnumerable<(string, decimal)> CestaValida() => new[]
    {
        ("PETR4", 30m),
        ("VALE3", 25m),
        ("ITUB4", 20m),
        ("BBDC4", 15m),
        ("WEGE3", 10m)
    };

    [Fact]
    public void Criar_ComDadosValidos_DeveRetornarCestaAtiva()
    {
        var cesta = CestaTopFive.Criar("Top Five Fev/2026", CestaValida());

        cesta.Ativa.Should().BeTrue();
        cesta.Itens.Should().HaveCount(5);
        cesta.Itens.Sum(i => i.Percentual.Valor).Should().Be(100m);
    }

    [Fact]
    public void Criar_Com4Ativos_DeveLancarDomainException()
    {
        var itens = CestaValida().Take(4);
        var act = () => CestaTopFive.Criar("Nome", itens);

        act.Should().Throw<DomainException>().And.Code.Should().Be("QUANTIDADE_ATIVOS_INVALIDA");
    }

    [Fact]
    public void Criar_ComPercentuaisDiferenteDe100_DeveLancarDomainException()
    {
        var itens = new[]
        {
            ("PETR4", 20m),
            ("VALE3", 20m),
            ("ITUB4", 20m),
            ("BBDC4", 20m),
            ("WEGE3", 15m)
        };
        var act = () => CestaTopFive.Criar("Nome", itens);

        act.Should().Throw<DomainException>().And.Code.Should().Be("PERCENTUAIS_INVALIDOS");
    }

    [Fact]
    public void Criar_ComTickersDuplicados_DeveLancarDomainException()
    {
        var itens = new[]
        {
            ("PETR4", 30m),
            ("PETR4", 20m),
            ("ITUB4", 20m),
            ("BBDC4", 15m),
            ("WEGE3", 15m)
        };
        var act = () => CestaTopFive.Criar("Nome", itens);

        act.Should().Throw<DomainException>().And.Code.Should().Be("TICKERS_DUPLICADOS");
    }

    [Fact]
    public void ObterTickersRemovidos_DeveDevolverTickersQueNaoEstaoNaNovaCesta()
    {
        var cestaAtual = CestaTopFive.Criar("Atual", CestaValida());
        var novaCesta = CestaTopFive.Criar("Nova", new[]
        {
            ("PETR4", 25m),
            ("VALE3", 25m),
            ("ITUB4", 25m),
            ("ABEV3", 15m),
            ("RENT3", 10m)
        });

        var removidos = cestaAtual.ObterTickersRemovidos(novaCesta);

        removidos.Should().BeEquivalentTo(new[] { "BBDC4", "WEGE3" });
    }

    [Fact]
    public void Desativar_DeveDefinirDataDesativacao()
    {
        var cesta = CestaTopFive.Criar("Top Five", CestaValida());
        cesta.Desativar();

        cesta.Ativa.Should().BeFalse();
        cesta.DataDesativacao.Should().NotBeNull();
    }
}

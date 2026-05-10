using ComprasProgramadas.Domain.Custodias;
using ComprasProgramadas.Domain.Shared;
using FluentAssertions;
using Xunit;

namespace ComprasProgramadas.Domain.Tests.Custodias;

public sealed class CustodiaFilhoteTests
{
    private static readonly Guid ClienteIdFixo = Guid.NewGuid();

    [Fact]
    public void Creditar_DeveCriarPosicaoSeNaoExistir()
    {
        var custodia = CustodiaFilhote.Criar(ClienteIdFixo);

        custodia.Creditar("PETR4", 10, 38.50m);

        var posicao = custodia.ObterPosicao("PETR4");
        posicao.Should().NotBeNull();
        posicao!.Quantidade.Should().Be(10);
        posicao.PrecoMedio.Valor.Should().BeApproximately(38.50m, 0.001m);
    }

    [Fact]
    public void Creditar_DeveRecalcularPrecoMedioCorretamente()
    {
        var custodia = CustodiaFilhote.Criar(ClienteIdFixo);

        custodia.Creditar("PETR4", 10, 40m);
        custodia.Creditar("PETR4", 10, 50m);

        var posicao = custodia.ObterPosicao("PETR4");
        posicao!.PrecoMedio.Valor.Should().BeApproximately(45m, 0.001m);
        posicao.Quantidade.Should().Be(20);
    }

    [Fact]
    public void Debitar_ComQuantidadeValida_DeveReduzirPosicao()
    {
        var custodia = CustodiaFilhote.Criar(ClienteIdFixo);
        custodia.Creditar("VALE3", 20, 62m);

        custodia.Debitar("VALE3", 5);

        custodia.ObterQuantidade("VALE3").Should().Be(15);
    }

    [Fact]
    public void Debitar_AlemDoSaldo_DeveLancarDomainException()
    {
        var custodia = CustodiaFilhote.Criar(ClienteIdFixo);
        custodia.Creditar("VALE3", 5, 62m);

        var act = () => custodia.Debitar("VALE3", 10);

        act.Should().Throw<DomainException>().And.Code.Should().Be("SALDO_INSUFICIENTE");
    }

    [Fact]
    public void Debitar_TickerInexistente_DeveLancarDomainException()
    {
        var custodia = CustodiaFilhote.Criar(ClienteIdFixo);

        var act = () => custodia.Debitar("ITUB4", 1);

        act.Should().Throw<DomainException>().And.Code.Should().Be("ATIVO_NAO_ENCONTRADO");
    }
}

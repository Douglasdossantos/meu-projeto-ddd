using ComprasProgramadas.Domain.Ordens;
using FluentAssertions;
using Xunit;

namespace ComprasProgramadas.Domain.Tests.Motor;

public sealed class OrdemCompraTests
{
    [Fact]
    public void AdicionarCompra_Com350Acoes_DeveSepararEmLoteEFracionario()
    {
        var ordem = OrdemCompra.Criar(DateOnly.FromDateTime(DateTime.Today), 10000m);

        ordem.AdicionarCompra("PETR4", 350, 38.50m);

        var itensPetr4 = ordem.Itens.Where(i => i.Ticker.StartsWith("PETR4")).ToList();
        itensPetr4.Should().HaveCount(2);

        var lotePadrao = itensPetr4.First(i => i.TipoMercado == TipoMercado.LotePadrao);
        lotePadrao.Quantidade.Should().Be(300);
        lotePadrao.Ticker.Should().Be("PETR4");

        var fracionario = itensPetr4.First(i => i.TipoMercado == TipoMercado.Fracionario);
        fracionario.Quantidade.Should().Be(50);
        fracionario.Ticker.Should().Be("PETR4F");
    }

    [Fact]
    public void AdicionarCompra_Com100Acoes_DeveGerarSomenteLotePadrao()
    {
        var ordem = OrdemCompra.Criar(DateOnly.FromDateTime(DateTime.Today), 5000m);

        ordem.AdicionarCompra("VALE3", 100, 62m);

        ordem.Itens.Should().ContainSingle();
        ordem.Itens[0].TipoMercado.Should().Be(TipoMercado.LotePadrao);
        ordem.Itens[0].Ticker.Should().Be("VALE3");
    }

    [Fact]
    public void AdicionarCompra_Com50Acoes_DeveGerarSomenteFracionario()
    {
        var ordem = OrdemCompra.Criar(DateOnly.FromDateTime(DateTime.Today), 2000m);

        ordem.AdicionarCompra("WEGE3", 50, 40m);

        ordem.Itens.Should().ContainSingle();
        ordem.Itens[0].TipoMercado.Should().Be(TipoMercado.Fracionario);
        ordem.Itens[0].Ticker.Should().Be("WEGE3F");
    }

    [Fact]
    public void ValorTotal_DeveCalcularCorretamente()
    {
        var ordem = OrdemCompra.Criar(DateOnly.FromDateTime(DateTime.Today), 10000m);
        ordem.AdicionarCompra("PETR4", 10, 38.50m);

        ordem.ValorTotal.Should().BeApproximately(385m, 0.01m);
    }
}

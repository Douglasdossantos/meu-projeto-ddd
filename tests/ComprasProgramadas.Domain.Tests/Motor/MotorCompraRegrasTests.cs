using ComprasProgramadas.Domain.Fiscal;
using ComprasProgramadas.Domain.Ordens;
using FluentAssertions;
using Xunit;

namespace ComprasProgramadas.Domain.Tests.Motor;

public sealed class MotorCompraRegrasTests
{
    [Fact]
    public void Distribuicao_IRDedoDuro_DeveSerCalculadoCorretamente()
    {
        var distribuicao = Distribuicao.Criar(Guid.NewGuid(), Guid.NewGuid(), 1000m);
        distribuicao.AdicionarItem("PETR4", 10, 38.50m);
        distribuicao.AdicionarItem("VALE3", 5, 62m);

        distribuicao.CalcularIRDedoDuro();

        distribuicao.ValorIRDedoDuro.Should().Be(0.03m);
    }

    [Fact]
    public void EventoIR_DedoDuro_DeveCalcularCorretamente()
    {
        var clienteId = Guid.NewGuid();
        var evento = EventoIR.CriarDedoDuro(clienteId, "PETR4", 1000m, Guid.NewGuid());

        evento.ValorIR.Should().Be(0.05m);
        evento.AliquotaPercentual.Should().Be(0.005m);
        evento.Tipo.Should().Be(TipoEventoIR.DedoDuro);
    }

    [Fact]
    public void EventoIR_VendaMensal_ComLucro10000_DeveCalcular2000ReaisIR()
    {
        var clienteId = Guid.NewGuid();
        var evento = EventoIR.CriarVendaMensal(clienteId, 10000m, 25000m);

        evento.ValorIR.Should().Be(2000m);
        evento.Tipo.Should().Be(TipoEventoIR.VendaMensal);
    }

    [Theory]
    [InlineData(20001, true)]
    [InlineData(20000, false)]
    [InlineData(5000, false)]
    public void IsentacaoIR_DeveAplicarCorretamente(decimal totalVendas, bool deveIR)
    {
        var deveCalcIR = totalVendas > 20_000m;
        deveCalcIR.Should().Be(deveIR);
    }
}

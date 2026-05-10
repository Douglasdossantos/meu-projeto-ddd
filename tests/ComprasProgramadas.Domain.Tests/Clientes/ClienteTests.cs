using ComprasProgramadas.Domain.Clientes;
using ComprasProgramadas.Domain.Clientes.Events;
using ComprasProgramadas.Domain.Shared;
using FluentAssertions;
using Xunit;

namespace ComprasProgramadas.Domain.Tests.Clientes;

public sealed class ClienteTests
{
    private const string NomeValido = "João da Silva";
    private const string CpfValido = "529.982.247-25";
    private const string EmailValido = "joao@email.com";
    private const decimal ValorValido = 1000m;

    [Fact]
    public void Criar_ComDadosValidos_DeveRetornarClienteAtivo()
    {
        var cliente = Cliente.Criar(NomeValido, CpfValido, EmailValido, ValorValido, 1);

        cliente.Nome.Should().Be(NomeValido);
        cliente.Ativo.Should().BeTrue();
        cliente.DataSaida.Should().BeNull();
        cliente.ContaGrafica.Should().NotBeNull();
        cliente.ContaGrafica.NumeroConta.Should().Be("FLH-000001");
    }

    [Fact]
    public void Criar_DevePublicarEventoDeAdesao()
    {
        var cliente = Cliente.Criar(NomeValido, CpfValido, EmailValido, ValorValido, 1);

        cliente.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<ClienteAderiuAoProdutoEvent>();
    }

    [Fact]
    public void SairDoProduto_QuandoAtivo_DeveDesativarEPublicarEvento()
    {
        var cliente = Cliente.Criar(NomeValido, CpfValido, EmailValido, ValorValido, 1);
        cliente.ClearDomainEvents();

        cliente.SairDoProduto();

        cliente.Ativo.Should().BeFalse();
        cliente.DataSaida.Should().NotBeNull();
        cliente.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<ClienteSaiuDoProdutoEvent>();
    }

    [Fact]
    public void SairDoProduto_QuandoJaInativo_DeveLancarDomainException()
    {
        var cliente = Cliente.Criar(NomeValido, CpfValido, EmailValido, ValorValido, 1);
        cliente.SairDoProduto();

        var act = () => cliente.SairDoProduto();

        act.Should().Throw<DomainException>()
            .WithMessage("*inativo*")
            .And.Code.Should().Be("CLIENTE_JA_INATIVO");
    }

    [Fact]
    public void AlterarValorMensal_ComValorValido_DeveAtualizarEPublicarEvento()
    {
        var cliente = Cliente.Criar(NomeValido, CpfValido, EmailValido, ValorValido, 1);
        cliente.ClearDomainEvents();

        cliente.AlterarValorMensal(3000m);

        cliente.ValorMensal.Valor.Should().Be(3000m);
        cliente.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<ValorMensalAlteradoEvent>();
    }

    [Fact]
    public void AlterarValorMensal_ComValorAbaixoMinimo_DeveLancarDomainException()
    {
        var cliente = Cliente.Criar(NomeValido, CpfValido, EmailValido, ValorValido, 1);

        var act = () => cliente.AlterarValorMensal(50m);

        act.Should().Throw<DomainException>().And.Code.Should().Be("VALOR_MENSAL_INVALIDO");
    }
}

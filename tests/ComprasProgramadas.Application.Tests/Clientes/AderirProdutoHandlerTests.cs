using ComprasProgramadas.Application.Clientes.Commands.AderirProduto;
using ComprasProgramadas.Application.Shared;
using ComprasProgramadas.Domain.Clientes;
using ComprasProgramadas.Domain.Custodias;
using ComprasProgramadas.Domain.Shared;
using FluentAssertions;
using Moq;
using Xunit;

namespace ComprasProgramadas.Application.Tests.Clientes;

public sealed class AderirProdutoHandlerTests
{
    private readonly Mock<IClienteRepository> _clienteRepo = new();
    private readonly Mock<ICustodiaRepository> _custodiaRepo = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private AderirProdutoHandler CriarHandler() =>
        new(_clienteRepo.Object, _custodiaRepo.Object, _uow.Object);

    [Fact]
    public async Task Handle_ComDadosValidos_DeveCriarClienteECustodia()
    {
        _clienteRepo.Setup(r => r.ExistePorCPFAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _clienteRepo.Setup(r => r.ObterProximoSequencialContaAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _uow.Setup(u => u.CommitAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var command = new AderirProdutoCommand("João Silva", "529.982.247-25", "joao@email.com", 1000m);
        var handler = CriarHandler();

        var resultado = await handler.Handle(command, CancellationToken.None);

        resultado.Should().NotBeNull();
        resultado.Nome.Should().Be("João Silva");
        resultado.Ativo.Should().BeTrue();
        resultado.ContaGrafica.NumeroConta.Should().Be("FLH-000001");

        _clienteRepo.Verify(r => r.AdicionarAsync(It.IsAny<Cliente>(), It.IsAny<CancellationToken>()), Times.Once);
        _custodiaRepo.Verify(r => r.AdicionarFilhoteAsync(It.IsAny<CustodiaFilhote>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ComCPFDuplicado_DeveLancarDomainException()
    {
        _clienteRepo.Setup(r => r.ExistePorCPFAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var command = new AderirProdutoCommand("João", "529.982.247-25", "joao@email.com", 1000m);
        var handler = CriarHandler();

        var act = () => handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("*CPF*")
            .Where(e => e.Code == "CLIENTE_CPF_DUPLICADO");
    }
}

using ComprasProgramadas.Application.Shared;
using ComprasProgramadas.Domain.Clientes;
using ComprasProgramadas.Domain.Shared;
using MediatR;

namespace ComprasProgramadas.Application.Clientes.Commands.SairProduto;

public sealed class SairProdutoHandler : IRequestHandler<SairProdutoCommand, SairProdutoResponse>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IUnitOfWork _uow;

    public SairProdutoHandler(IClienteRepository clienteRepository, IUnitOfWork uow)
    {
        _clienteRepository = clienteRepository;
        _uow = uow;
    }

    public async Task<SairProdutoResponse> Handle(SairProdutoCommand request, CancellationToken cancellationToken)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(request.ClienteId, cancellationToken)
            ?? throw new DomainException("Cliente não encontrado.", "CLIENTE_NAO_ENCONTRADO");

        cliente.SairDoProduto();

        await _clienteRepository.AtualizarAsync(cliente, cancellationToken);
        await _uow.CommitAsync(cancellationToken);

        return new SairProdutoResponse(
            cliente.Id,
            cliente.Nome,
            cliente.Ativo,
            cliente.DataSaida!.Value,
            "Adesão encerrada. Sua posição em custódia foi mantida.");
    }
}

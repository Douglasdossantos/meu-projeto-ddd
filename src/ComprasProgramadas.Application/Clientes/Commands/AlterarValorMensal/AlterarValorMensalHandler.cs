using ComprasProgramadas.Application.Shared;
using ComprasProgramadas.Domain.Clientes;
using ComprasProgramadas.Domain.Shared;
using MediatR;

namespace ComprasProgramadas.Application.Clientes.Commands.AlterarValorMensal;

public sealed class AlterarValorMensalHandler : IRequestHandler<AlterarValorMensalCommand, AlterarValorMensalResponse>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly IUnitOfWork _uow;

    public AlterarValorMensalHandler(IClienteRepository clienteRepository, IUnitOfWork uow)
    {
        _clienteRepository = clienteRepository;
        _uow = uow;
    }

    public async Task<AlterarValorMensalResponse> Handle(AlterarValorMensalCommand request, CancellationToken cancellationToken)
    {
        var cliente = await _clienteRepository.ObterPorIdAsync(request.ClienteId, cancellationToken)
            ?? throw new DomainException("Cliente não encontrado.", "CLIENTE_NAO_ENCONTRADO");

        var valorAnterior = cliente.ValorMensal.Valor;
        cliente.AlterarValorMensal(request.NovoValorMensal);

        await _clienteRepository.AtualizarAsync(cliente, cancellationToken);
        await _uow.CommitAsync(cancellationToken);

        return new AlterarValorMensalResponse(
            cliente.Id,
            valorAnterior,
            cliente.ValorMensal.Valor,
            DateTime.UtcNow,
            "Valor mensal atualizado. O novo valor será considerado a partir da próxima data de compra.");
    }
}

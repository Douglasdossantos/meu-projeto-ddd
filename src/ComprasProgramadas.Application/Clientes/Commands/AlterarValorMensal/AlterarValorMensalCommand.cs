using MediatR;

namespace ComprasProgramadas.Application.Clientes.Commands.AlterarValorMensal;

public sealed record AlterarValorMensalCommand(Guid ClienteId, decimal NovoValorMensal) : IRequest<AlterarValorMensalResponse>;

public sealed record AlterarValorMensalResponse(
    Guid ClienteId,
    decimal ValorMensalAnterior,
    decimal ValorMensalNovo,
    DateTime DataAlteracao,
    string Mensagem
);

using ComprasProgramadas.Application.Motor.Services;
using MediatR;

namespace ComprasProgramadas.Application.Motor.Commands.ExecutarCompra;

public sealed class ExecutarCompraHandler : IRequestHandler<ExecutarCompraCommand, ExecutarCompraResponse>
{
    private readonly IMotorCompraService _motorCompraService;

    public ExecutarCompraHandler(IMotorCompraService motorCompraService)
        => _motorCompraService = motorCompraService;

    public async Task<ExecutarCompraResponse> Handle(ExecutarCompraCommand request, CancellationToken cancellationToken)
    {
        return await _motorCompraService.ExecutarAsync(request.DataReferencia, cancellationToken);
    }
}

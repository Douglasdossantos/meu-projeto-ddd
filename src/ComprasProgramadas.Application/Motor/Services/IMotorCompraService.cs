using ComprasProgramadas.Application.Motor.Commands.ExecutarCompra;

namespace ComprasProgramadas.Application.Motor.Services;

public interface IMotorCompraService
{
    Task<ExecutarCompraResponse> ExecutarAsync(DateOnly dataReferencia, CancellationToken ct = default);
    bool EhDiaDeCompra(DateOnly data);
}

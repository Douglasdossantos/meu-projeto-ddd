namespace ComprasProgramadas.Application.Shared;

public interface IEventPublisher
{
    Task PublicarAsync<T>(string topico, T mensagem, CancellationToken ct = default) where T : class;
}

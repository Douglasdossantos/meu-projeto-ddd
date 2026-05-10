namespace ComprasProgramadas.Application.Shared;

public interface ICotahistService
{
    Task ImportarArquivoAsync(string caminhoArquivo, CancellationToken ct = default);
    Task ImportarUltimoDisponivel(CancellationToken ct = default);
}

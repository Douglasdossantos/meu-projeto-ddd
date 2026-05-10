using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Fiscal;

public enum TipoEventoIR { DedoDuro, VendaMensal }

public sealed class EventoIR : Entity
{
    public Guid ClienteId { get; private set; }
    public TipoEventoIR Tipo { get; private set; }
    public string Ticker { get; private set; }
    public decimal ValorBase { get; private set; }
    public decimal AliquotaPercentual { get; private set; }
    public decimal ValorIR { get; private set; }
    public DateTime DataEvento { get; private set; }
    public Guid? DistribuicaoId { get; private set; }
    public bool Publicado { get; private set; }

    private EventoIR() : base() { Ticker = string.Empty; }

    public static EventoIR CriarDedoDuro(Guid clienteId, string ticker, decimal valorOperacao, Guid distribuicaoId)
    {
        const decimal aliquota = 0.00005m;
        return new EventoIR
        {
            ClienteId = clienteId,
            Tipo = TipoEventoIR.DedoDuro,
            Ticker = ticker,
            ValorBase = valorOperacao,
            AliquotaPercentual = 0.005m,
            ValorIR = Math.Round(valorOperacao * aliquota, 2),
            DataEvento = DateTime.UtcNow,
            DistribuicaoId = distribuicaoId
        };
    }

    public static EventoIR CriarVendaMensal(Guid clienteId, decimal lucroLiquido, decimal totalVendas)
    {
        const decimal aliquota = 0.20m;
        return new EventoIR
        {
            ClienteId = clienteId,
            Tipo = TipoEventoIR.VendaMensal,
            Ticker = "MULTIPLOS",
            ValorBase = lucroLiquido,
            AliquotaPercentual = 20m,
            ValorIR = Math.Round(lucroLiquido * aliquota, 2),
            DataEvento = DateTime.UtcNow
        };
    }

    public void MarcarComoPublicado() => Publicado = true;
}

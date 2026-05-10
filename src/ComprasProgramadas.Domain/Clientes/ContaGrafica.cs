using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Clientes;

public enum TipoConta { Master, Filhote }

public sealed class ContaGrafica : Entity
{
    public string NumeroConta { get; private set; }
    public TipoConta Tipo { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public Guid ClienteId { get; private set; }

    private ContaGrafica() : base() { NumeroConta = string.Empty; }

    internal ContaGrafica(Guid clienteId, string numeroConta) : base()
    {
        ClienteId = clienteId;
        NumeroConta = numeroConta;
        Tipo = TipoConta.Filhote;
        DataCriacao = DateTime.UtcNow;
    }
}

using ComprasProgramadas.Domain.Shared;
using System.Text.RegularExpressions;

namespace ComprasProgramadas.Domain.Cestas.ValueObjects;

public sealed class Ticker : ValueObject
{
    private static readonly Regex Padrao = new(@"^[A-Z]{4}\d{1,2}$", RegexOptions.Compiled);

    public string Codigo { get; }

    private Ticker(string codigo) => Codigo = codigo;

    public static Ticker Criar(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new DomainException("Ticker não pode ser vazio.", "TICKER_INVALIDO");

        var normalizado = valor.Trim().ToUpperInvariant();

        if (!Padrao.IsMatch(normalizado))
            throw new DomainException($"Ticker '{valor}' possui formato inválido. Esperado: 4 letras + 1-2 números (ex: PETR4).", "TICKER_INVALIDO");

        return new Ticker(normalizado);
    }

    public string ToFracionario() => $"{Codigo}F";

    public override string ToString() => Codigo;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Codigo;
    }
}

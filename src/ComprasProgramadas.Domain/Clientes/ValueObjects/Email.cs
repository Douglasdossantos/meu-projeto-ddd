using ComprasProgramadas.Domain.Shared;
using System.Text.RegularExpressions;

namespace ComprasProgramadas.Domain.Clientes.ValueObjects;

public sealed class Email : ValueObject
{
    private static readonly Regex Padrao = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public string Endereco { get; }

    private Email(string endereco) => Endereco = endereco;

    public static Email Criar(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new DomainException("E-mail não pode ser vazio.", "EMAIL_INVALIDO");

        if (!Padrao.IsMatch(valor))
            throw new DomainException("Formato de e-mail inválido.", "EMAIL_INVALIDO");

        return new Email(valor.Trim().ToLowerInvariant());
    }

    public override string ToString() => Endereco;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Endereco;
    }
}

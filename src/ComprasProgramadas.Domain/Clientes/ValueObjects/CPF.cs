using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Clientes.ValueObjects;

public sealed class CPF : ValueObject
{
    public string Numero { get; }

    private CPF(string numero) => Numero = numero;

    public static CPF Criar(string valor)
    {
        var limpo = new string(valor.Where(char.IsDigit).ToArray());

        if (limpo.Length != 11)
            throw new DomainException("CPF deve conter 11 dígitos.", "CPF_INVALIDO");

        if (limpo.Distinct().Count() == 1)
            throw new DomainException("CPF inválido.", "CPF_INVALIDO");

        if (!ValidarDigitos(limpo))
            throw new DomainException("CPF inválido.", "CPF_INVALIDO");

        return new CPF(limpo);
    }

    private static bool ValidarDigitos(string cpf)
    {
        int[] multiplicadores1 = [10, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] multiplicadores2 = [11, 10, 9, 8, 7, 6, 5, 4, 3, 2];

        var soma = cpf.Take(9).Select((c, i) => (c - '0') * multiplicadores1[i]).Sum();
        var resto = soma % 11;
        var digito1 = resto < 2 ? 0 : 11 - resto;

        if (cpf[9] - '0' != digito1) return false;

        soma = cpf.Take(10).Select((c, i) => (c - '0') * multiplicadores2[i]).Sum();
        resto = soma % 11;
        var digito2 = resto < 2 ? 0 : 11 - resto;

        return cpf[10] - '0' == digito2;
    }

    public override string ToString() => Numero;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Numero;
    }
}

using ComprasProgramadas.Domain.Clientes.Events;
using ComprasProgramadas.Domain.Clientes.ValueObjects;
using ComprasProgramadas.Domain.Shared;

namespace ComprasProgramadas.Domain.Clientes;

public sealed class Cliente : AggregateRoot
{
    public string Nome { get; private set; }
    public CPF CPF { get; private set; }
    public Email Email { get; private set; }
    public ValorMensal ValorMensal { get; private set; }
    public bool Ativo { get; private set; }
    public DateTime DataAdesao { get; private set; }
    public DateTime? DataSaida { get; private set; }
    public ContaGrafica ContaGrafica { get; private set; }

    private Cliente() : base()
    {
        Nome = string.Empty;
        CPF = null!;
        Email = null!;
        ValorMensal = null!;
        ContaGrafica = null!;
    }

    public static Cliente Criar(string nome, string cpf, string email, decimal valorMensal, int sequencialConta)
    {
        var cliente = new Cliente
        {
            Nome = nome.Trim(),
            CPF = CPF.Criar(cpf),
            Email = Email.Criar(email),
            ValorMensal = ValorMensal.Criar(valorMensal),
            Ativo = true,
            DataAdesao = DateTime.UtcNow
        };

        var numeroConta = $"FLH-{sequencialConta:D6}";
        cliente.ContaGrafica = new ContaGrafica(cliente.Id, numeroConta);

        cliente.RaiseEvent(new ClienteAderiuAoProdutoEvent(
            cliente.Id,
            cliente.Nome,
            cliente.CPF.Numero,
            cliente.ValorMensal.Valor,
            cliente.ContaGrafica.Id));

        return cliente;
    }

    public void SairDoProduto()
    {
        if (!Ativo)
            throw new DomainException("Cliente já está inativo.", "CLIENTE_JA_INATIVO");

        Ativo = false;
        DataSaida = DateTime.UtcNow;

        RaiseEvent(new ClienteSaiuDoProdutoEvent(Id));
    }

    public void AlterarValorMensal(decimal novoValor)
    {
        if (!Ativo)
            throw new DomainException("Não é possível alterar o valor de um cliente inativo.", "CLIENTE_INATIVO");

        var valorAnterior = ValorMensal.Valor;
        ValorMensal = ValorMensal.Criar(novoValor);

        RaiseEvent(new ValorMensalAlteradoEvent(Id, valorAnterior, ValorMensal.Valor));
    }
}

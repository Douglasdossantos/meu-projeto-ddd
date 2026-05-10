using ComprasProgramadas.Domain.Clientes.ValueObjects;
using ComprasProgramadas.Domain.Shared;
using FluentAssertions;
using Xunit;

namespace ComprasProgramadas.Domain.Tests.Clientes;

public sealed class CPFTests
{
    [Theory]
    [InlineData("529.982.247-25")]
    [InlineData("52998224725")]
    public void Criar_ComCpfValido_DeveRetornarCPF(string cpf)
    {
        var resultado = CPF.Criar(cpf);
        resultado.Numero.Should().Be("52998224725");
    }

    [Theory]
    [InlineData("111.111.111-11")]
    [InlineData("000.000.000-00")]
    [InlineData("123.456.789-00")]
    [InlineData("")]
    [InlineData("12345")]
    public void Criar_ComCpfInvalido_DeveLancarDomainException(string cpf)
    {
        var act = () => CPF.Criar(cpf);
        act.Should().Throw<DomainException>().And.Code.Should().Be("CPF_INVALIDO");
    }

    [Fact]
    public void Criar_DeveArmazenarApenasDigitos()
    {
        var cpf = CPF.Criar("529.982.247-25");
        cpf.Numero.Should().NotContain(".").And.NotContain("-");
        cpf.Numero.Length.Should().Be(11);
    }

    [Fact]
    public void Igualdade_ComMesmoCPF_DeveSerIgual()
    {
        var cpf1 = CPF.Criar("52998224725");
        var cpf2 = CPF.Criar("529.982.247-25");
        cpf1.Should().Be(cpf2);
    }
}

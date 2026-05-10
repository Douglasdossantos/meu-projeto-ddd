using ComprasProgramadas.Application.Shared;
using ComprasProgramadas.Domain.Clientes;
using ComprasProgramadas.Domain.Custodias;
using ComprasProgramadas.Domain.Shared;
using MediatR;

namespace ComprasProgramadas.Application.Clientes.Commands.AderirProduto;

public sealed class AderirProdutoHandler : IRequestHandler<AderirProdutoCommand, AderirProdutoResponse>
{
    private readonly IClienteRepository _clienteRepository;
    private readonly ICustodiaRepository _custodiaRepository;
    private readonly IUnitOfWork _uow;

    public AderirProdutoHandler(
        IClienteRepository clienteRepository,
        ICustodiaRepository custodiaRepository,
        IUnitOfWork uow)
    {
        _clienteRepository = clienteRepository;
        _custodiaRepository = custodiaRepository;
        _uow = uow;
    }

    public async Task<AderirProdutoResponse> Handle(AderirProdutoCommand request, CancellationToken cancellationToken)
    {
        var cpfLimpo = new string(request.CPF.Where(char.IsDigit).ToArray());

        if (await _clienteRepository.ExistePorCPFAsync(cpfLimpo, cancellationToken))
            throw new DomainException("CPF já cadastrado no sistema.", "CLIENTE_CPF_DUPLICADO");

        var sequencial = await _clienteRepository.ObterProximoSequencialContaAsync(cancellationToken);

        var cliente = Cliente.Criar(request.Nome, request.CPF, request.Email, request.ValorMensal, sequencial);

        await _clienteRepository.AdicionarAsync(cliente, cancellationToken);

        var custodia = CustodiaFilhote.Criar(cliente.Id);
        await _custodiaRepository.AdicionarFilhoteAsync(custodia, cancellationToken);

        await _uow.CommitAsync(cancellationToken);

        return new AderirProdutoResponse(
            cliente.Id,
            cliente.Nome,
            cliente.CPF.Numero,
            cliente.Email.Endereco,
            cliente.ValorMensal.Valor,
            cliente.Ativo,
            cliente.DataAdesao,
            new ContaGraficaDto(
                cliente.ContaGrafica.Id,
                cliente.ContaGrafica.NumeroConta,
                "FILHOTE",
                cliente.ContaGrafica.DataCriacao));
    }
}

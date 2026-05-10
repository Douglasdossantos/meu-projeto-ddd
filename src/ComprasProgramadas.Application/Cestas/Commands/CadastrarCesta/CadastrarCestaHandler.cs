using ComprasProgramadas.Application.Rebalanceamento.Services;
using ComprasProgramadas.Application.Shared;
using ComprasProgramadas.Domain.Cestas;
using ComprasProgramadas.Domain.Clientes;
using MediatR;

namespace ComprasProgramadas.Application.Cestas.Commands.CadastrarCesta;

public sealed class CadastrarCestaHandler : IRequestHandler<CadastrarCestaCommand, CadastrarCestaResponse>
{
    private readonly ICestaRepository _cestaRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IRebalanceamentoService _rebalanceamentoService;
    private readonly IUnitOfWork _uow;

    public CadastrarCestaHandler(
        ICestaRepository cestaRepository,
        IClienteRepository clienteRepository,
        IRebalanceamentoService rebalanceamentoService,
        IUnitOfWork uow)
    {
        _cestaRepository = cestaRepository;
        _clienteRepository = clienteRepository;
        _rebalanceamentoService = rebalanceamentoService;
        _uow = uow;
    }

    public async Task<CadastrarCestaResponse> Handle(CadastrarCestaCommand request, CancellationToken cancellationToken)
    {
        var cestaAtual = await _cestaRepository.ObterAtivaAsync(cancellationToken);

        var novaCesta = CestaTopFive.Criar(
            request.Nome,
            request.Itens.Select(i => (i.Ticker, i.Percentual)),
            cestaAtual?.Id);

        await _cestaRepository.AdicionarAsync(novaCesta, cancellationToken);

        bool rebalanceamentoDisparado = false;
        IReadOnlyList<string>? ativosRemovidos = null;
        IReadOnlyList<string>? ativosAdicionados = null;
        CestaAnteriorDto? cestaAnteriorDto = null;

        if (cestaAtual is not null)
        {
            ativosRemovidos = cestaAtual.ObterTickersRemovidos(novaCesta);
            ativosAdicionados = cestaAtual.ObterTickersAdicionados(novaCesta);

            cestaAtual.Desativar();
            await _cestaRepository.AtualizarAsync(cestaAtual, cancellationToken);
            cestaAnteriorDto = new CestaAnteriorDto(cestaAtual.Id, cestaAtual.Nome, cestaAtual.DataDesativacao!.Value);

            if (ativosRemovidos.Count > 0 || ativosAdicionados.Count > 0)
            {
                await _uow.CommitAsync(cancellationToken);
                await _rebalanceamentoService.ExecutarPorMudancaDeCestaAsync(cestaAtual, novaCesta, cancellationToken);
                rebalanceamentoDisparado = true;
            }
        }

        await _uow.CommitAsync(cancellationToken);

        var clientes = await _clienteRepository.ObterAtivosAsync(cancellationToken);
        var mensagem = cestaAtual is null
            ? "Primeira cesta cadastrada com sucesso."
            : $"Cesta atualizada. Rebalanceamento {(rebalanceamentoDisparado ? "disparado" : "não necessário")} para {clientes.Count} clientes ativos.";

        return new CadastrarCestaResponse(
            novaCesta.Id,
            novaCesta.Nome,
            novaCesta.Ativa,
            novaCesta.DataCriacao,
            novaCesta.Itens.Select(i => new CestaItemDto(i.Ticker.Codigo, i.Percentual.Valor)).ToList(),
            cestaAnteriorDto,
            rebalanceamentoDisparado,
            ativosRemovidos,
            ativosAdicionados,
            mensagem);
    }
}

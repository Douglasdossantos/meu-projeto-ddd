using ComprasProgramadas.Domain.Cestas;
using ComprasProgramadas.Domain.Clientes;
using ComprasProgramadas.Domain.Cotacoes;
using ComprasProgramadas.Domain.Custodias;
using ComprasProgramadas.Domain.Fiscal;
using ComprasProgramadas.Domain.Ordens;
using Microsoft.EntityFrameworkCore;

namespace ComprasProgramadas.Infrastructure.Persistence;

public sealed class ComprasDbContext : DbContext
{
    public ComprasDbContext(DbContextOptions<ComprasDbContext> options) : base(options) { }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<ContaGrafica> ContasGraficas => Set<ContaGrafica>();
    public DbSet<CestaTopFive> CestasTopFive => Set<CestaTopFive>();
    public DbSet<CestaItem> ItensDeBasket => Set<CestaItem>();
    public DbSet<CustodiaFilhote> CustodiasFilhote => Set<CustodiaFilhote>();
    public DbSet<CustodiaMaster> CustodiasMaster => Set<CustodiaMaster>();
    public DbSet<PosicaoAtivo> PosicoesAtivos => Set<PosicaoAtivo>();
    public DbSet<OrdemCompra> OrdensCompra => Set<OrdemCompra>();
    public DbSet<ItemOrdem> ItensOrdem => Set<ItemOrdem>();
    public DbSet<Distribuicao> Distribuicoes => Set<Distribuicao>();
    public DbSet<ItemDistribuicao> ItensDistribuicao => Set<ItemDistribuicao>();
    public DbSet<Cotacao> Cotacoes => Set<Cotacao>();
    public DbSet<EventoIR> EventosIR => Set<EventoIR>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ComprasDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}

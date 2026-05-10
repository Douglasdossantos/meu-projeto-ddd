using ComprasProgramadas.Domain.Ordens;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComprasProgramadas.Infrastructure.Persistence.Configurations;

public sealed class OrdemCompraConfiguration : IEntityTypeConfiguration<OrdemCompra>
{
    public void Configure(EntityTypeBuilder<OrdemCompra> builder)
    {
        builder.ToTable("ordens_compra");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id");
        builder.Property(o => o.DataReferencia).HasColumnName("data_referencia").IsRequired();
        builder.Property(o => o.DataExecucao).HasColumnName("data_execucao").IsRequired();
        builder.Property(o => o.Status).HasColumnName("status").HasConversion<string>().IsRequired();
        builder.Property(o => o.ValorConsolidado).HasColumnName("valor_consolidado").HasPrecision(18, 2).IsRequired();

        builder.HasMany(o => o.Itens)
            .WithOne()
            .HasForeignKey(i => i.OrdemCompraId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(o => o.DataReferencia).HasDatabaseName("ix_ordens_data_referencia");
        builder.Ignore(o => o.DomainEvents);
    }
}

public sealed class ItemOrdemConfiguration : IEntityTypeConfiguration<ItemOrdem>
{
    public void Configure(EntityTypeBuilder<ItemOrdem> builder)
    {
        builder.ToTable("itens_ordem");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnName("id");
        builder.Property(i => i.OrdemCompraId).HasColumnName("ordem_compra_id").IsRequired();
        builder.Property(i => i.Ticker).HasColumnName("ticker").HasMaxLength(10).IsRequired();
        builder.Property(i => i.TipoMercado).HasColumnName("tipo_mercado").HasConversion<string>().IsRequired();
        builder.Property(i => i.Quantidade).HasColumnName("quantidade").IsRequired();
        builder.Property(i => i.PrecoUnitario).HasColumnName("preco_unitario").HasPrecision(18, 2).IsRequired();
        builder.Ignore(i => i.ValorTotal);
    }
}

public sealed class DistribuicaoConfiguration : IEntityTypeConfiguration<Distribuicao>
{
    public void Configure(EntityTypeBuilder<Distribuicao> builder)
    {
        builder.ToTable("distribuicoes");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id");
        builder.Property(d => d.OrdemCompraId).HasColumnName("ordem_compra_id").IsRequired();
        builder.Property(d => d.ClienteId).HasColumnName("cliente_id").IsRequired();
        builder.Property(d => d.ValorAporte).HasColumnName("valor_aporte").HasPrecision(18, 2).IsRequired();
        builder.Property(d => d.DataDistribuicao).HasColumnName("data_distribuicao").IsRequired();
        builder.Property(d => d.ValorIRDedoDuro).HasColumnName("valor_ir_dedo_duro").HasPrecision(18, 2);

        builder.HasMany(d => d.Itens)
            .WithOne()
            .HasForeignKey(i => i.DistribuicaoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(d => d.ValorTotalOperacao);
        builder.Ignore(d => d.DomainEvents);
        builder.HasIndex(d => d.ClienteId).HasDatabaseName("ix_distribuicoes_cliente");
    }
}

public sealed class ItemDistribuicaoConfiguration : IEntityTypeConfiguration<ItemDistribuicao>
{
    public void Configure(EntityTypeBuilder<ItemDistribuicao> builder)
    {
        builder.ToTable("itens_distribuicao");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnName("id");
        builder.Property(i => i.DistribuicaoId).HasColumnName("distribuicao_id").IsRequired();
        builder.Property(i => i.Ticker).HasColumnName("ticker").HasMaxLength(10).IsRequired();
        builder.Property(i => i.Quantidade).HasColumnName("quantidade").IsRequired();
        builder.Property(i => i.PrecoUnitario).HasColumnName("preco_unitario").HasPrecision(18, 2).IsRequired();
        builder.Ignore(i => i.ValorOperacao);
    }
}

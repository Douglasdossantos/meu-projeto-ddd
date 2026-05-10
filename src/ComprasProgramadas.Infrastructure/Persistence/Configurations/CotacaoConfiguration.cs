using ComprasProgramadas.Domain.Cotacoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComprasProgramadas.Infrastructure.Persistence.Configurations;

public sealed class CotacaoConfiguration : IEntityTypeConfiguration<Cotacao>
{
    public void Configure(EntityTypeBuilder<Cotacao> builder)
    {
        builder.ToTable("cotacoes");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Ticker).HasColumnName("ticker").HasMaxLength(10).IsRequired();
        builder.Property(c => c.DataPregao).HasColumnName("data_pregao").IsRequired();
        builder.Property(c => c.Abertura).HasColumnName("abertura").HasPrecision(18, 2).IsRequired();
        builder.Property(c => c.Fechamento).HasColumnName("fechamento").HasPrecision(18, 2).IsRequired();
        builder.Property(c => c.Maximo).HasColumnName("maximo").HasPrecision(18, 2).IsRequired();
        builder.Property(c => c.Minimo).HasColumnName("minimo").HasPrecision(18, 2).IsRequired();
        builder.Property(c => c.Volume).HasColumnName("volume").IsRequired();

        builder.HasIndex(c => new { c.Ticker, c.DataPregao })
            .IsUnique()
            .HasDatabaseName("ix_cotacoes_ticker_data");
    }
}

public sealed class EventoIRConfiguration : IEntityTypeConfiguration<Domain.Fiscal.EventoIR>
{
    public void Configure(EntityTypeBuilder<Domain.Fiscal.EventoIR> builder)
    {
        builder.ToTable("eventos_ir");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.ClienteId).HasColumnName("cliente_id").IsRequired();
        builder.Property(e => e.Tipo).HasColumnName("tipo").HasConversion<string>().IsRequired();
        builder.Property(e => e.Ticker).HasColumnName("ticker").HasMaxLength(20).IsRequired();
        builder.Property(e => e.ValorBase).HasColumnName("valor_base").HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.AliquotaPercentual).HasColumnName("aliquota_percentual").HasPrecision(8, 4).IsRequired();
        builder.Property(e => e.ValorIR).HasColumnName("valor_ir").HasPrecision(18, 2).IsRequired();
        builder.Property(e => e.DataEvento).HasColumnName("data_evento").IsRequired();
        builder.Property(e => e.DistribuicaoId).HasColumnName("distribuicao_id");
        builder.Property(e => e.Publicado).HasColumnName("publicado").IsRequired();
    }
}

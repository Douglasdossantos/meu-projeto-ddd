using ComprasProgramadas.Domain.Cestas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComprasProgramadas.Infrastructure.Persistence.Configurations;

public sealed class CestaTopFiveConfiguration : IEntityTypeConfiguration<CestaTopFive>
{
    public void Configure(EntityTypeBuilder<CestaTopFive> builder)
    {
        builder.ToTable("cestas_top_five");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Nome).HasColumnName("nome").HasMaxLength(200).IsRequired();
        builder.Property(c => c.Ativa).HasColumnName("ativa").IsRequired();
        builder.Property(c => c.DataCriacao).HasColumnName("data_criacao").IsRequired();
        builder.Property(c => c.DataDesativacao).HasColumnName("data_desativacao");

        builder.HasMany(c => c.Itens)
            .WithOne()
            .HasForeignKey(i => i.CestaTopFiveId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(c => c.DomainEvents);
        builder.HasIndex(c => c.Ativa).HasDatabaseName("ix_cestas_ativa");
    }
}

public sealed class CestaItemConfiguration : IEntityTypeConfiguration<CestaItem>
{
    public void Configure(EntityTypeBuilder<CestaItem> builder)
    {
        builder.ToTable("cesta_itens");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnName("id");
        builder.Property(i => i.CestaTopFiveId).HasColumnName("cesta_top_five_id").IsRequired();

        builder.OwnsOne(i => i.Ticker, t =>
        {
            t.Property(x => x.Codigo).HasColumnName("ticker").HasMaxLength(10).IsRequired();
        });

        builder.OwnsOne(i => i.Percentual, p =>
        {
            p.Property(x => x.Valor).HasColumnName("percentual").HasPrecision(5, 2).IsRequired();
        });
    }
}

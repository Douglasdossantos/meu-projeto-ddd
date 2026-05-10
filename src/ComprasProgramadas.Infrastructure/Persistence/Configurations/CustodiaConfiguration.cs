using ComprasProgramadas.Domain.Custodias;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComprasProgramadas.Infrastructure.Persistence.Configurations;

public sealed class CustodiaFilhoteConfiguration : IEntityTypeConfiguration<CustodiaFilhote>
{
    public void Configure(EntityTypeBuilder<CustodiaFilhote> builder)
    {
        builder.ToTable("custodias_filhote");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.ClienteId).HasColumnName("cliente_id").IsRequired();

        builder.HasMany(c => c.Posicoes)
            .WithOne()
            .HasForeignKey(p => p.CustodiaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => c.ClienteId).IsUnique().HasDatabaseName("ix_custodias_filhote_cliente");
        builder.Ignore(c => c.DomainEvents);
    }
}

public sealed class CustodiaMasterConfiguration : IEntityTypeConfiguration<CustodiaMaster>
{
    public void Configure(EntityTypeBuilder<CustodiaMaster> builder)
    {
        builder.ToTable("custodias_master");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.NumeroConta).HasColumnName("numero_conta").HasMaxLength(20).IsRequired();

        builder.HasMany(c => c.Posicoes)
            .WithOne()
            .HasForeignKey(p => p.CustodiaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(c => c.DomainEvents);
    }
}

public sealed class PosicaoAtivoConfiguration : IEntityTypeConfiguration<PosicaoAtivo>
{
    public void Configure(EntityTypeBuilder<PosicaoAtivo> builder)
    {
        builder.ToTable("posicoes_ativos");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id");
        builder.Property(p => p.CustodiaId).HasColumnName("custodia_id").IsRequired();
        builder.Property(p => p.Ticker).HasColumnName("ticker").HasMaxLength(10).IsRequired();
        builder.Property(p => p.Quantidade).HasColumnName("quantidade").IsRequired();
        builder.Property(p => p.UltimaAtualizacao).HasColumnName("ultima_atualizacao").IsRequired();

        builder.OwnsOne(p => p.PrecoMedio, pm =>
        {
            pm.Property(x => x.Valor).HasColumnName("preco_medio").HasPrecision(18, 6).IsRequired();
        });
    }
}

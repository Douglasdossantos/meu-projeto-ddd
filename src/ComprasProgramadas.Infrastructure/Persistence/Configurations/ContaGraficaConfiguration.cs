using ComprasProgramadas.Domain.Clientes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComprasProgramadas.Infrastructure.Persistence.Configurations;

public sealed class ContaGraficaConfiguration : IEntityTypeConfiguration<ContaGrafica>
{
    public void Configure(EntityTypeBuilder<ContaGrafica> builder)
    {
        builder.ToTable("contas_graficas");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.ClienteId).HasColumnName("cliente_id").IsRequired();
        builder.Property(c => c.NumeroConta).HasColumnName("numero_conta").HasMaxLength(20).IsRequired();
        builder.Property(c => c.Tipo).HasColumnName("tipo").HasConversion<string>().IsRequired();
        builder.Property(c => c.DataCriacao).HasColumnName("data_criacao").IsRequired();
        builder.HasIndex(c => c.NumeroConta).IsUnique().HasDatabaseName("ix_contas_graficas_numero");
    }
}

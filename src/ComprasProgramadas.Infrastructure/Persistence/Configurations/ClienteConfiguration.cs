using ComprasProgramadas.Domain.Clientes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ComprasProgramadas.Infrastructure.Persistence.Configurations;

public sealed class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("clientes");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Nome).HasColumnName("nome").HasMaxLength(200).IsRequired();
        builder.Property(c => c.Ativo).HasColumnName("ativo").IsRequired();
        builder.Property(c => c.DataAdesao).HasColumnName("data_adesao").IsRequired();
        builder.Property(c => c.DataSaida).HasColumnName("data_saida");

        builder.OwnsOne(c => c.CPF, cpf =>
        {
            cpf.Property(x => x.Numero).HasColumnName("cpf").HasMaxLength(11).IsRequired();
            cpf.HasIndex(x => x.Numero).IsUnique().HasDatabaseName("ix_clientes_cpf");
        });

        builder.OwnsOne(c => c.Email, email =>
        {
            email.Property(x => x.Endereco).HasColumnName("email").HasMaxLength(254).IsRequired();
        });

        builder.OwnsOne(c => c.ValorMensal, vm =>
        {
            vm.Property(x => x.Valor).HasColumnName("valor_mensal").HasPrecision(18, 2).IsRequired();
        });

        builder.HasOne(c => c.ContaGrafica)
            .WithOne()
            .HasForeignKey<ContaGrafica>(cg => cg.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(c => c.DomainEvents);
    }
}

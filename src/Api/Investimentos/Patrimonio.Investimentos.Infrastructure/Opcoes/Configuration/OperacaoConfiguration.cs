using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Patrimonio.Investimentos.Domain.Opcoes.Entities;

namespace Patrimonio.Investimentos.Infrastructure.Opcoes.Configuration;

/// <summary>
/// Configura o mapeamento da entidade <see cref="Operacao"/> para o banco de dados.
/// </summary>
internal sealed class OperacaoConfiguration : IEntityTypeConfiguration<Operacao>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Operacao> builder)
    {
        builder.ToTable("Operacoes");

        builder.HasKey(o => o.Id);

        builder.ComplexProperty(o => o.Strike, valor =>
        {
            valor.Property(d => d.Valor)
                 .HasColumnName("Strike")
                 .HasPrecision(18, 2)
                 .IsRequired();
        });

        builder.ComplexProperty(o => o.Preco, valor =>
        {
            valor.Property(d => d.Valor)
                 .HasColumnName("Preco")
                 .HasPrecision(18, 2)
                 .IsRequired();
        });

        builder.ComplexProperty(o => o.Liquidacao, valor =>
        {
            valor.Property(d => d.Valor)
                 .HasColumnName("Liquidacao")
                 .HasPrecision(18, 2)
                 .IsRequired();
        });

        builder.ComplexProperty(o => o.Registro, valor =>
        {
            valor.Property(d => d.Valor)
                 .HasColumnName("Registro")
                 .HasPrecision(18, 2)
                 .IsRequired();
        });

        builder.ComplexProperty(o => o.Emolumentos, valor =>
        {
            valor.Property(d => d.Valor)
                 .HasColumnName("Emolumentos")
                 .HasPrecision(18, 2)
                 .IsRequired();
        });

        builder.ComplexProperty(o => o.Corretagem, valor =>
        {
            valor.Property(d => d.Valor)
                 .HasColumnName("Corretagem")
                 .HasPrecision(18, 2)
                 .IsRequired();
        });

        builder.ComplexProperty(o => o.Iss, valor =>
        {
            valor.Property(d => d.Valor)
                 .HasColumnName("Iss")
                 .HasPrecision(18, 2)
                 .IsRequired();
        });

        builder.HasOne<Estrategia>()
               .WithMany()
               .HasForeignKey(o => o.EstrategiaId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

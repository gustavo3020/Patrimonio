using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Patrimonio.Investimentos.Domain.Opcoes.Entities;

namespace Patrimonio.Investimentos.Infrastructure.Opcoes.Configuration;

/// <summary>
/// Configura o mapeamento da entidade <see cref="Estrategia"/> para o banco de dados.
/// </summary>
internal sealed class EstrategiaConfiguration : IEntityTypeConfiguration<Estrategia>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Estrategia> builder)
    {
        builder.ToTable("Estrategias");

        builder.HasKey(e => e.Id);

        builder.ComplexProperty(e => e.Descricao, descricao =>
        {
            descricao.Property(d => d.Valor)
                     .HasColumnName("Descricao")
                     .HasMaxLength(500)
                     .IsRequired();
        });

        builder.HasOne<Ativo>()
               .WithMany()
               .HasForeignKey(e => e.AtivoId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

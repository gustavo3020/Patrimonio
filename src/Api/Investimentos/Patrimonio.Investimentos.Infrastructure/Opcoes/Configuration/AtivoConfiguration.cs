using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Patrimonio.Investimentos.Domain.Opcoes.Entities;

namespace Patrimonio.Investimentos.Infrastructure.Opcoes.Configuration;

/// <summary>
/// Configura o mapeamento da entidade <see cref="Ativo"/> para o banco de dados.
/// </summary>
internal sealed class AtivoConfiguration : IEntityTypeConfiguration<Ativo>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Ativo> builder)
    {
        builder.ToTable("Ativos");

        builder.HasKey(c => c.Id);

        builder.OwnsOne(c => c.Nome, nome =>
        {
            nome.Property(n => n.Valor)
                .HasColumnName("Nome")
                .HasMaxLength(200);

            nome.Property(n => n.Normalizado)
                .HasColumnName("NomeNormalizado")
                .HasMaxLength(200);

            nome.HasIndex(n => n.Normalizado)
                .IsUnique();
        });

        builder.OwnsOne(a => a.Ticker, ticker =>
        {
            ticker.Property(t => t.Valor)
                  .HasColumnName("Ticker")
                  .HasMaxLength(10);

            ticker.HasIndex(t => t.Valor)
                  .IsUnique();
        });
    }
}

using Microsoft.EntityFrameworkCore;
using Patrimonio.Investimentos.Domain.Opcoes.Entities;

namespace Patrimonio.Investimentos.Infrastructure.Persistence;

/// <summary>
/// Representa o contexto de persistência do módulo investimentos.
/// </summary>
/// <param name="options">Opções de configuração do contexto do Entity Framework Core.</param>
internal sealed class InvestimentosDbContext(DbContextOptions<InvestimentosDbContext> options) : DbContext(options)
{
    // Coleções
    public DbSet<Ativo> Ativos => Set<Ativo>();
    public DbSet<Estrategia> Estrategias => Set<Estrategia>();
    public DbSet<Operacao> Operacoes => Set<Operacao>();

    /// <summary>
    /// Configura o modelo de dados do módulo investimentos.
    /// </summary>
    /// <param name="modelBuilder">
    /// Construtor utilizado para configurar o modelo de dados.
    /// </param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema("investimentos");

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(InvestimentosDbContext).Assembly);
    }
}

using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Investimentos.Wpf.Opcoes.ViewModels;
using Patrimonio.Wpf.Core.Navigation;

namespace Patrimonio.Investimentos.Wpf.Opcoes.Navigation;

/// <summary>
/// Responsável pela navegação da funcionalidade de estratégias.
/// </summary>
public sealed partial class EstrategiaNavigation(
    IServiceProvider serviceProvider) : NavigationBase
{
    /// <summary>
    /// Abre a tela de alteração da estratégia selecionada.
    /// </summary>
    public async Task AbrirAlteracaoAsync(int estrategiaId, CancellationToken cancellationToken)
    {
        var viewModel = serviceProvider.GetRequiredService<EstrategiaAlteracaoViewModel>();

        await viewModel.InicializarAsync(voltar: AbrirListaAsync, estrategiaId, cancellationToken);

        ConteudoAtual = viewModel;
    }

    /// <summary>
    /// Abre a tela de criação de estratégia.
    /// </summary>
    public async Task AbrirCriacaoAsync(CancellationToken cancellationToken)
    {
        var viewModel = serviceProvider.GetRequiredService<EstrategiaCriacaoViewModel>();

        await viewModel.InicializarAsync(voltar: AbrirListaAsync, cancellationToken);

        ConteudoAtual = viewModel;
    }

    /// <summary>
    /// Abre a tela de listagem de estratégias.
    /// </summary>
    public async Task AbrirListaAsync(CancellationToken cancellationToken)
    {
        var viewModel = serviceProvider.GetRequiredService<EstrategiaListaViewModel>();

        await viewModel.InicializarAsync(cancellationToken);

        ConteudoAtual = viewModel;
    }

    /// <summary>
    /// Abre a tela de listagem de operações.
    /// </summary>
    public async Task AbrirOperacoesAsync(int estrategiaId, CancellationToken cancellationToken)
    {
        var navigation = serviceProvider.GetRequiredService<OperacaoNavigation>();
        navigation.Inicializar(voltar: AbrirListaAsync, estrategiaId);

        await navigation.AbrirListaAsync(cancellationToken);

        ConteudoAtual = navigation;
    }
}

using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Investimentos.Wpf.Opcoes.ViewModels;
using Patrimonio.Wpf.Core.Navigation;

namespace Patrimonio.Investimentos.Wpf.Opcoes.Navigation;

/// <summary>
/// Responsável pela navegação da funcionalidade de ativos.
/// </summary>
public sealed partial class AtivoNavigation(
    IServiceProvider serviceProvider) : NavigationBase
{
    /// <summary>
    /// Abre a tela de alteração do ativo selecionado.
    /// </summary>
    public async Task AbrirAlteracaoAsync(int ativoId, CancellationToken cancellationToken)
    {
        var viewModel = serviceProvider.GetRequiredService<AtivoAlteracaoViewModel>();

        await viewModel.InicializarAsync(voltar: AbrirListaAsync, ativoId, cancellationToken);

        ConteudoAtual = viewModel;
    }

    /// <summary>
    /// Abre a tela de criação de ativo.
    /// </summary>
    public void AbrirCriacao()
    {
        var viewModel = serviceProvider.GetRequiredService<AtivoCriacaoViewModel>();

        viewModel.Inicializar(voltar: AbrirListaAsync);

        ConteudoAtual = viewModel;
    }

    /// <summary>
    /// Abre a tela de listagem de ativos.
    /// </summary>
    public async Task AbrirListaAsync(CancellationToken cancellationToken)
    {
        var viewModel = serviceProvider.GetRequiredService<AtivoListaViewModel>();

        await viewModel.InicializarAsync(cancellationToken);

        ConteudoAtual = viewModel;
    }
}

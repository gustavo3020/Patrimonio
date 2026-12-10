using CommunityToolkit.Mvvm.Input;
using Patrimonio.Investimentos.Wpf.Opcoes.Navigation;
using Patrimonio.Wpf.Core.Navigation;
using System.Windows.Controls;

namespace Patrimonio.Investimentos.Wpf.Navigation;

/// <summary>
/// Responsável pela navegação do módulo de investimentos.
/// </summary>
public sealed partial class InvestimentosNavigation(
    AtivoNavigation ativoNavigation,
    EstrategiaNavigation estrategiaNavigation,
    OperacaoNavigation operacaoNavigation) : NavigationBase
{
    public UserControl? Menu { get; private set; }

    public void Inicializar()
    {
        Menu = new InvestimentosNavigationView { DataContext = this };
    }

    /// <summary>
    /// Abre a funcionalidade de ativos.
    /// </summary>
    [RelayCommand]
    private async Task AbrirAtivos(CancellationToken cancellationToken)
    {
        await ativoNavigation.AbrirListaAsync(cancellationToken);

        ConteudoAtual = ativoNavigation;
    }

    /// <summary>
    /// Abre a funcionalidade de estratégias.
    /// </summary>
    [RelayCommand]
    private async Task AbrirEstrategias(CancellationToken cancellationToken)
    {
        await estrategiaNavigation.AbrirListaAsync(cancellationToken);

        ConteudoAtual = estrategiaNavigation;
    }

    /// <summary>
    /// Abre a funcionalidade de operações.
    /// </summary>
    [RelayCommand]
    private async Task AbrirOperacoes(CancellationToken cancellationToken)
    {
        operacaoNavigation.Limpar();

        await operacaoNavigation.AbrirListaAsync(cancellationToken);

        ConteudoAtual = operacaoNavigation;
    }
}

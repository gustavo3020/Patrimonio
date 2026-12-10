using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Investimentos.Wpf.Opcoes.ViewModels;
using Patrimonio.Wpf.Core.Navigation;

namespace Patrimonio.Investimentos.Wpf.Opcoes.Navigation;

/// <summary>
/// Responsável pela navegação da funcionalidade de operações.
/// </summary>
public sealed partial class OperacaoNavigation(
    IServiceProvider serviceProvider) : NavigationBase
{
    private Func<CancellationToken, Task>? _voltar = _ => Task.CompletedTask;
    private int? _estrategiaId;

    public void Inicializar(
        Func<CancellationToken, Task> voltar,
        int estrategiaId)
    {
        _voltar = voltar;
        _estrategiaId = estrategiaId;
    }

    /// <summary>
    /// Abre a tela de alteração do operação selecionado.
    /// </summary>
    public async Task AbrirAlteracaoAsync(int operacaoId, CancellationToken cancellationToken)
    {
        var viewModel = serviceProvider.GetRequiredService<OperacaoAlteracaoViewModel>();

        await viewModel.InicializarAsync(voltar: AbrirListaAsync, operacaoId, cancellationToken);

        ConteudoAtual = viewModel;
    }

    /// <summary>
    /// Abre a tela de criação de operação.
    /// </summary>
    public void AbrirCriacao()
    {
        if (_estrategiaId is null)
            return;

        var viewModel = serviceProvider.GetRequiredService<OperacaoCriacaoViewModel>();

        viewModel.Inicializar(voltar: AbrirListaAsync, _estrategiaId.Value);

        ConteudoAtual = viewModel;
    }

    /// <summary>
    /// Abre a tela de listagem de operações.
    /// </summary>
    public async Task AbrirListaAsync(CancellationToken cancellationToken)
    {
        var viewModel = serviceProvider.GetRequiredService<OperacaoListaViewModel>();

        await viewModel.InicializarAsync(_voltar, _estrategiaId, cancellationToken);

        ConteudoAtual = viewModel;
    }

    /// <summary>
    /// Abre a tela de fechamento de operações.
    /// </summary>
    public void FecharOperacao(int operacaoId)
    {
        var viewModel = serviceProvider.GetRequiredService<OperacaoFechamentoViewModel>();

        viewModel.Inicializar(AbrirListaAsync, operacaoId);

        ConteudoAtual = viewModel;
    }

    public void Limpar()
    {
        _voltar = null;
        _estrategiaId = null;
    }
}

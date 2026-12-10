using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Wpf.Opcoes.HttpClients;
using Patrimonio.Investimentos.Wpf.Opcoes.Navigation;
using Patrimonio.Wpf.Core.Dialogs;
using Patrimonio.Wpf.Core.Exceptions;
using Patrimonio.Wpf.Core.ViewModels;
using System.Collections.ObjectModel;

namespace Patrimonio.Investimentos.Wpf.Opcoes.ViewModels;

/// <summary>
/// ViewModel responsável pela listagem de operações.
/// </summary>
internal sealed partial class OperacaoListaViewModel(
    OperacaoHttpClient client,
    OperacaoNavigation navigation,
    ExceptionHandler exceptionHandler,
    IDialogService dialogService) : BaseViewModel
{
    /// <inheritdoc />
    public override string Titulo => $"Operações ({Operacoes.Count})";

    partial void OnOperacoesChanged(ObservableCollection<OperacaoListaDto> value)
    {
        value.CollectionChanged += (_, __) => OnPropertyChanged(nameof(Titulo));
        OnPropertyChanged(nameof(Titulo));
    }

    [ObservableProperty]
    public partial ObservableCollection<OperacaoListaDto> Operacoes { get; set; } = [];

    private Func<CancellationToken, Task>? _voltar = _ => Task.CompletedTask;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AbrirAlteracaoCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExcluirCommand))]
    public partial OperacaoListaDto? Selecionado { get; set; }

    private bool AlterarHabilitado =>
        Selecionado != null &&
        !Carregando;

    private bool VoltarHabilitado =>
        _voltar != null &&
        !Carregando;

    /// <summary>
    /// Carrega os operações disponíveis.
    /// </summary>
    /// <param name="voltar">Função de callback utilizada para retornar à tela anterior.</param>
    /// <param name="estrategiaId">Identificador da estrategia cujos operações devem ser recuperados.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    public async Task InicializarAsync(
        Func<CancellationToken, Task>? voltar,
        int? estrategiaId,
        CancellationToken cancellationToken)
    {
        try
        {
            Carregando = true;
            _voltar = voltar;

            var resultado = await client.ListarAsync(estrategiaId, cancellationToken);

            Operacoes = new ObservableCollection<OperacaoListaDto>(resultado);
        }
        catch (Exception ex)
        {
            exceptionHandler.Handle(ex);
        }
        finally
        {
            Carregando = false;
        }
    }

    [RelayCommand(CanExecute = nameof(VoltarHabilitado))]
    private void AbrirCriacao() => navigation.AbrirCriacao();

    [RelayCommand(CanExecute = nameof(AlterarHabilitado))]
    private void FecharOperacao() => navigation.FecharOperacao(Selecionado!.Id);

    [RelayCommand(CanExecute = nameof(AlterarHabilitado))]
    private async Task AbrirAlteracaoAsync(CancellationToken cancellationToken)
        => await navigation.AbrirAlteracaoAsync(Selecionado!.Id, cancellationToken);

    [RelayCommand(CanExecute = nameof(AlterarHabilitado))]
    private async Task Excluir(CancellationToken cancellationToken)
    {
        var resultado = dialogService.ShowConfirmation("Tem certeza que deseja excluir essa operação?");

        if (!resultado)
            return;

        try
        {
            Carregando = true;

            await client.ExcluirAsync(Selecionado!.Id, cancellationToken);

            Operacoes.Remove(Selecionado);
            Selecionado = null;
        }
        catch (Exception ex)
        {
            exceptionHandler.Handle(ex);
        }
        finally
        {
            Carregando = false;
        }
    }

    [RelayCommand(CanExecute = nameof(VoltarHabilitado))]
    private async Task VoltarAsync(CancellationToken cancellationToken)
    {
        await _voltar!(cancellationToken);
    }
}

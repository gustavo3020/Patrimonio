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
/// ViewModel responsável pela listagem de estratégias.
/// </summary>
internal sealed partial class EstrategiaListaViewModel(
    EstrategiaHttpClient client,
    EstrategiaNavigation navigation,
    ExceptionHandler exceptionHandler,
    IDialogService dialogService) : BaseViewModel
{
    /// <inheritdoc />
    public override string Titulo => $"Estratégias ({Estrategias.Count})";

    partial void OnEstrategiasChanged(ObservableCollection<EstrategiaListaDto> value)
    {
        value.CollectionChanged += (_, __) => OnPropertyChanged(nameof(Titulo));
        OnPropertyChanged(nameof(Titulo));
    }

    [ObservableProperty]
    public partial ObservableCollection<EstrategiaListaDto> Estrategias { get; set; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AbrirOperacoesCommand))]
    [NotifyCanExecuteChangedFor(nameof(AbrirAlteracaoCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExcluirCommand))]
    public partial EstrategiaListaDto? Selecionado { get; set; }

    private bool AlterarHabilitado => Selecionado != null && !Carregando;

    /// <summary>
    /// Carrega as estratégias disponíveis.
    /// </summary>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    public async Task InicializarAsync(CancellationToken cancellationToken)
    {
        try
        {
            Carregando = true;

            var resultado = await client.ListarAsync(cancellationToken);

            Estrategias = new ObservableCollection<EstrategiaListaDto>(resultado);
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

    [RelayCommand(CanExecute = nameof(AlterarHabilitado))]
    private async Task AbrirOperacoesAsync(CancellationToken cancellationToken)
        => await navigation.AbrirOperacoesAsync(Selecionado!.Id, cancellationToken);

    [RelayCommand]
    private async Task AbrirCriacaoAsync(CancellationToken cancellationToken)
        => await navigation.AbrirCriacaoAsync(cancellationToken);

    [RelayCommand(CanExecute = nameof(AlterarHabilitado))]
    private async Task AbrirAlteracaoAsync(CancellationToken cancellationToken)
        => await navigation.AbrirAlteracaoAsync(Selecionado!.Id, cancellationToken);

    [RelayCommand(CanExecute = nameof(AlterarHabilitado))]
    private async Task ExcluirAsync(CancellationToken cancellationToken)
    {
        var resultado = dialogService.ShowConfirmation("Tem certeza que deseja excluir essa estratégia?");

        if (!resultado)
            return;

        try
        {
            Carregando = true;

            await client.ExcluirAsync(Selecionado!.Id, cancellationToken);

            Estrategias.Remove(Selecionado);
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
}

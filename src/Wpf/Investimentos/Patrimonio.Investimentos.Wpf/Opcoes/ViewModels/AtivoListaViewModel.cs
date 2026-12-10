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
/// ViewModel responsável pela listagem de ativos.
/// </summary>
internal sealed partial class AtivoListaViewModel(
    AtivoHttpClient client,
    AtivoNavigation navigation,
    ExceptionHandler exceptionHandler,
    IDialogService dialogService) : BaseViewModel
{
    /// <inheritdoc />
    public override string Titulo => $"Ativos ({Ativos.Count})";

    partial void OnAtivosChanged(ObservableCollection<AtivoListaDto> value)
    {
        value.CollectionChanged += (_, __) => OnPropertyChanged(nameof(Titulo));
        OnPropertyChanged(nameof(Titulo));
    }

    [ObservableProperty]
    public partial ObservableCollection<AtivoListaDto> Ativos { get; set; } = [];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AbrirAlteracaoCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExcluirCommand))]
    public partial AtivoListaDto? Selecionado { get; set; }

    private bool AlterarHabilitado =>
        Selecionado != null &&
        !Carregando;

    /// <summary>
    /// Carrega os ativos disponíveis.
    /// </summary>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    public async Task InicializarAsync(CancellationToken cancellationToken)
    {
        try
        {
            Carregando = true;

            var resultado = await client.ListarAsync(cancellationToken);

            Ativos = new ObservableCollection<AtivoListaDto>(resultado);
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

    [RelayCommand]
    private void AbrirCriacao() => navigation.AbrirCriacao();

    [RelayCommand(CanExecute = nameof(AlterarHabilitado))]
    private async Task AbrirAlteracaoAsync(CancellationToken cancellationToken)
        => await navigation.AbrirAlteracaoAsync(Selecionado!.Id, cancellationToken);

    [RelayCommand(CanExecute = nameof(AlterarHabilitado))]
    private async Task Excluir(CancellationToken cancellationToken)
    {
        var resultado = dialogService.ShowConfirmation("Tem certeza que deseja excluir esse ativo?");

        if (!resultado)
            return;

        try
        {
            Carregando = true;

            await client.ExcluirAsync(Selecionado!.Id, cancellationToken);

            Ativos.Remove(Selecionado);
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

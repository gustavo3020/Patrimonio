using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Wpf.Opcoes.HttpClients;
using Patrimonio.Wpf.Core.Exceptions;
using Patrimonio.Wpf.Core.ViewModels;

namespace Patrimonio.Investimentos.Wpf.Opcoes.ViewModels;

/// <summary>
/// ViewModel responsável pelo fechamento de operações.
/// </summary>
internal sealed partial class OperacaoFechamentoViewModel(
    OperacaoHttpClient client,
    ExceptionHandler exceptionHandler) : BaseViewModel
{
    private Func<CancellationToken, Task> _voltar = _ => Task.CompletedTask;

    /// <inheritdoc />
    public override string Titulo => "Fechar operação";

    [ObservableProperty] public partial DateTime DataEncerramento { get; set; } = DateTime.Today;
    [ObservableProperty] public partial bool Exercido { get; set; }
    [ObservableProperty] public partial decimal Preco { get; set; }
    [ObservableProperty] public partial decimal Liquidacao { get; set; }
    [ObservableProperty] public partial decimal Registro { get; set; }
    [ObservableProperty] public partial decimal Emolumentos { get; set; }
    [ObservableProperty] public partial decimal Corretagem { get; set; }
    [ObservableProperty] public partial decimal Iss { get; set; }

    private int _operacaoId;

    /// <summary>
    /// Carrega os dados da operação a ser fechada.
    /// </summary>
    /// <param name="voltar">Função de callback utilizada para retornar à tela anterior.</param>
    /// <param name="operacaoId">Identificador da operação a ser fechada.</param>
    public void Inicializar(
        Func<CancellationToken, Task> voltar,
        int operacaoId)
    {
        _voltar = voltar;
        _operacaoId = operacaoId;
    }

    /// <summary>
    /// Realiza o fechamento da operação atual.
    /// </summary>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    [RelayCommand]
    private async Task SalvarAsync(CancellationToken cancellationToken)
    {
        try
        {
            Carregando = true;

            await client.FecharAsync(
                _operacaoId,
                new OperacaoFechamentoDto
                {
                    DataEncerramento = DateOnly.FromDateTime(DataEncerramento),
                    Exercido = Exercido,
                    Preco = Preco,
                    Liquidacao = Liquidacao,
                    Registro = Registro,
                    Emolumentos = Emolumentos,
                    Corretagem = Corretagem,
                    Iss = Iss
                },
                cancellationToken);

            await _voltar(cancellationToken);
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
    private async Task CancelarAsync(CancellationToken cancellationToken)
    {
        await _voltar(cancellationToken);
    }
}

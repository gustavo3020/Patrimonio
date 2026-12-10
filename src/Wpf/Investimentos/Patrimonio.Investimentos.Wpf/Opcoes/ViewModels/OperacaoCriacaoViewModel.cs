using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.SharedKernel.Opcoes.Enums;
using Patrimonio.Investimentos.Wpf.Opcoes.HttpClients;
using Patrimonio.Wpf.Core.Exceptions;
using Patrimonio.Wpf.Core.ViewModels;

namespace Patrimonio.Investimentos.Wpf.Opcoes.ViewModels;

/// <summary>
/// ViewModel responsável pela criação de operações.
/// </summary>
internal sealed partial class OperacaoCriacaoViewModel(
    OperacaoHttpClient client,
    ExceptionHandler exceptionHandler) : BaseViewModel
{
    private Func<CancellationToken, Task> _voltar = _ => Task.CompletedTask;
    private int _estrategiaId;

    /// <inheritdoc />
    public override string Titulo => "Nova operação";

    [ObservableProperty] public partial DateTime Data { get; set; } = DateTime.Today;
    [ObservableProperty] public partial TipoOpcao TipoOpcao { get; set; }
    [ObservableProperty] public partial TipoNegociacao TipoNegociacao { get; set; }
    [ObservableProperty] public partial string Opcao { get; set; }
    [ObservableProperty] public partial DateTime Vencimento { get; set; } = DateTime.Today;
    [ObservableProperty] public partial decimal Strike { get; set; }
    [ObservableProperty] public partial int Quantidade { get; set; } = 100;
    [ObservableProperty] public partial decimal Preco { get; set; }
    [ObservableProperty] public partial decimal Liquidacao { get; set; }
    [ObservableProperty] public partial decimal Registro { get; set; }
    [ObservableProperty] public partial decimal Emolumentos { get; set; }
    [ObservableProperty] public partial decimal Corretagem { get; set; }
    [ObservableProperty] public partial decimal Iss { get; set; }

    public static IReadOnlyCollection<TipoOpcao> TiposOpcao { get; } = Enum.GetValues<TipoOpcao>();
    public static IReadOnlyCollection<TipoNegociacao> TiposNegociacao { get; } = Enum.GetValues<TipoNegociacao>();

    /// <summary>
    /// Carrega os dados necessários para o funcionamento da tela.
    /// </summary>
    /// <param name="voltar">Função de callback utilizada para retornar à tela anterior.</param>
    /// <param name="estrategiaId">Identificador da estrategia atual.</param>
    public void Inicializar(
        Func<CancellationToken, Task> voltar,
        int estrategiaId)
    {
        _voltar = voltar;
        _estrategiaId = estrategiaId;
    }

    /// <summary>
    /// Cria uma nova operação utilizando os dados informados no formulário.
    /// </summary>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    [RelayCommand]
    private async Task SalvarAsync(CancellationToken cancellationToken)
    {
        try
        {
            Carregando = true;

            await client.CriarAsync(
                new OperacaoCriacaoDto
                {
                    Data = DateOnly.FromDateTime(Data),
                    TipoOpcao = TipoOpcao,
                    TipoNegociacao = TipoNegociacao,
                    Opcao = Opcao,
                    Vencimento = DateOnly.FromDateTime(Vencimento),
                    Strike = Strike,
                    Quantidade = Quantidade,
                    Preco = Preco,
                    Liquidacao = Liquidacao,
                    Registro = Registro,
                    Emolumentos = Emolumentos,
                    Corretagem = Corretagem,
                    Iss = Iss,
                    EstrategiaId = _estrategiaId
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

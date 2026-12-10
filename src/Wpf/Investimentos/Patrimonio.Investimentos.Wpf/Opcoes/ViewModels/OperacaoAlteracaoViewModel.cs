using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.SharedKernel.Opcoes.Enums;
using Patrimonio.Investimentos.Wpf.Opcoes.HttpClients;
using Patrimonio.Wpf.Core.Exceptions;
using Patrimonio.Wpf.Core.ViewModels;

namespace Patrimonio.Investimentos.Wpf.Opcoes.ViewModels;

/// <summary>
/// ViewModel responsável pela alteração de operações.
/// </summary>
internal sealed partial class OperacaoAlteracaoViewModel(
    OperacaoHttpClient client,
    ExceptionHandler exceptionHandler) : BaseViewModel
{
    private Func<CancellationToken, Task> _voltar = _ => Task.CompletedTask;
    private int _operacaoId;

    /// <inheritdoc />
    public override string Titulo => "Editar operação";

    [ObservableProperty] public partial DateTime Data { get; set; }
    [ObservableProperty] public partial TipoOpcao TipoOpcao { get; set; }
    [ObservableProperty] public partial TipoNegociacao TipoNegociacao { get; set; }
    [ObservableProperty] public partial string Opcao { get; set; }
    [ObservableProperty] public partial DateTime Vencimento { get; set; }
    [ObservableProperty] public partial decimal Strike { get; set; }
    [ObservableProperty] public partial int Quantidade { get; set; }
    [ObservableProperty] public partial decimal Preco { get; set; }
    [ObservableProperty] public partial decimal Liquidacao { get; set; }
    [ObservableProperty] public partial decimal Registro { get; set; }
    [ObservableProperty] public partial decimal Emolumentos { get; set; }
    [ObservableProperty] public partial decimal Corretagem { get; set; }
    [ObservableProperty] public partial decimal Iss { get; set; }
    [ObservableProperty] public partial DateTime? Encerramento { get; set; }
    [ObservableProperty] public partial bool? Exercido { get; set; }

    public static IReadOnlyCollection<TipoOpcao> TiposOpcao { get; } = Enum.GetValues<TipoOpcao>();
    public static IReadOnlyCollection<TipoNegociacao> TiposNegociacao { get; } = Enum.GetValues<TipoNegociacao>();

    /// <summary>
    /// Carrega os dados da operação a ser alterada.
    /// </summary>
    /// <param name="voltar">Função de callback utilizada para retornar à tela anterior.</param>
    /// <param name="operacaoId">Identificador da operação a ser carregada.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    public async Task InicializarAsync(
        Func<CancellationToken, Task> voltar,
        int operacaoId,
        CancellationToken cancellationToken)
    {
        try
        {
            Carregando = true;
            _voltar = voltar;
            _operacaoId = operacaoId;

            var operacao = await client.ObterPorIdAsync(
                operacaoId,
                cancellationToken);

            Data = operacao.Data.ToDateTime(TimeOnly.MinValue);
            TipoOpcao = operacao.TipoOpcao;
            TipoNegociacao = operacao.TipoNegociacao;
            Opcao = operacao.Opcao;
            Vencimento = operacao.Vencimento.ToDateTime(TimeOnly.MinValue);
            Strike = operacao.Strike;
            Quantidade = operacao.Quantidade;
            Preco = operacao.Preco;
            Liquidacao = operacao.Liquidacao;
            Registro = operacao.Registro;
            Emolumentos = operacao.Emolumentos;
            Corretagem = operacao.Corretagem;
            Iss = operacao.Iss;
            Encerramento = operacao.Encerramento?.ToDateTime(TimeOnly.MinValue);
            Exercido = operacao.Exercido;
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

    /// <summary>
    /// Salva as alterações realizadas na operação.
    /// </summary>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    [RelayCommand]
    private async Task SalvarAsync(CancellationToken cancellationToken)
    {
        try
        {
            Carregando = true;

            await client.AlterarAsync(
                _operacaoId,
                new OperacaoAlteracaoDto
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
                    Encerramento = Encerramento.HasValue
                        ? DateOnly.FromDateTime(Encerramento.Value)
                        : null,
                    Exercido = Exercido,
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

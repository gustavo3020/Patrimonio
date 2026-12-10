using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Patrimonio.Contracts.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Wpf.Opcoes.HttpClients;
using Patrimonio.Wpf.Core.Exceptions;
using Patrimonio.Wpf.Core.ViewModels;

namespace Patrimonio.Investimentos.Wpf.Opcoes.ViewModels;

/// <summary>
/// ViewModel responsável pela alteração de estratégias.
/// </summary>
internal sealed partial class EstrategiaAlteracaoViewModel(
    EstrategiaHttpClient client,
    ExceptionHandler exceptionHandler) : BaseViewModel
{
    private Func<CancellationToken, Task> _voltar = _ => Task.CompletedTask;

    /// <inheritdoc />
    public override string Titulo => "Editar estratégia";

    [ObservableProperty] public partial int EstrategiaId { get; set; }
    [ObservableProperty] public partial int AtivoId { get; set; }
    [ObservableProperty] public partial string Descricao { get; set; }
    [ObservableProperty] public partial DateTime DataInicio { get; set; } = DateTime.Today;
    [ObservableProperty] public partial IReadOnlyCollection<OpcaoDto> Ativos { get; set; } = [];

    /// <summary>
    /// Carrega os dados da estratégia a ser alterada.
    /// </summary>
    /// <param name="voltar">Função de callback utilizada para retornar à tela anterior.</param>
    /// <param name="estrategiaId">Identificador da estratégia a ser carregada.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    public async Task InicializarAsync(
        Func<CancellationToken, Task> voltar,
        int estrategiaId,
        CancellationToken cancellationToken)
    {
        try
        {
            Carregando = true;
            _voltar = voltar;
            EstrategiaId = estrategiaId;

            var estrategiaTask = client.ObterPorIdAsync(
                estrategiaId,
                cancellationToken);

            var opcoesTask = client.ObterOpcoesCriacaoAsync(
                cancellationToken);

            await Task.WhenAll(
                estrategiaTask,
                opcoesTask);

            var estrategia = await estrategiaTask;
            var opcoes = await opcoesTask;

            AtivoId = estrategia.AtivoId;
            Descricao = estrategia.Descricao;
            DataInicio = estrategia.DataInicio.ToDateTime(TimeOnly.MinValue);

            Ativos = opcoes.Ativos;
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
    /// Salva as alterações realizadas na estratégia.
    /// </summary>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    [RelayCommand]
    private async Task SalvarAsync(CancellationToken cancellationToken)
    {
        try
        {
            Carregando = true;

            await client.AlterarAsync(
                EstrategiaId,
                new EstrategiaAlteracaoDto
                {
                    AtivoId = AtivoId,
                    Descricao = Descricao,
                    DataInicio = DateOnly.FromDateTime(DataInicio)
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

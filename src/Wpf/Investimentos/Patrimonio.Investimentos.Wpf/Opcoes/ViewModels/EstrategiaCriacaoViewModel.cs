using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Patrimonio.Contracts.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Wpf.Opcoes.HttpClients;
using Patrimonio.Wpf.Core.Exceptions;
using Patrimonio.Wpf.Core.ViewModels;

namespace Patrimonio.Investimentos.Wpf.Opcoes.ViewModels;

/// <summary>
/// ViewModel responsável pela criação de estratégias.
/// </summary>
internal sealed partial class EstrategiaCriacaoViewModel(
    EstrategiaHttpClient client,
    ExceptionHandler exceptionHandler) : BaseViewModel
{
    private Func<CancellationToken, Task> _voltar = _ => Task.CompletedTask;

    /// <inheritdoc />
    public override string Titulo => "Nova estratégia";

    [ObservableProperty] public partial int AtivoId { get; set; }
    [ObservableProperty] public partial string Descricao { get; set; }
    [ObservableProperty] public partial DateTime DataInicio { get; set; } = DateTime.Today;
    [ObservableProperty] public partial IReadOnlyCollection<OpcaoDto> Ativos { get; set; } = [];

    /// <summary>
    /// Carrega os ativos disponíveis para seleção no formulário.
    /// </summary>
    /// <param name="voltar">Função de callback utilizada para retornar à tela anterior.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    public async Task InicializarAsync(
        Func<CancellationToken, Task> voltar,
        CancellationToken cancellationToken)
    {
        try
        {
            Carregando = true;
            _voltar = voltar;

            var opcoes = await client.ObterOpcoesCriacaoAsync(cancellationToken);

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
    /// Cria uma nova estratégia utilizando os dados informados no formulário.
    /// </summary>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    [RelayCommand]
    private async Task SalvarAsync(CancellationToken cancellationToken)
    {
        try
        {
            Carregando = true;

            await client.CriarAsync(
                new EstrategiaCriacaoDto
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

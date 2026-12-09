using Patrimonio.Financas.Wpf.Navigation;
using Patrimonio.Investimentos.Wpf.Navigation;
using Patrimonio.Wpf.Core.Navigation;

namespace Patrimonio.Wpf.Navigation;

/// <summary>
/// Responsável pela navegação principal entre os módulos da aplicação.
/// </summary>
public sealed partial class AppNavigation(
    FinancasNavigation financasNavigation,
    InvestimentosNavigation investimentosNavigation) : NavigationBase
{
    public string Titulo { get; } = "Patrimonio";

    public FinancasNavigation FinancasNavigation { get; } = financasNavigation;
    public InvestimentosNavigation InvestimentosNavigation { get; } = investimentosNavigation;

    public void Inicializar()
    {
        FinancasNavigation.Inicializar();
        InvestimentosNavigation.Inicializar();

        FinancasNavigation.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(FinancasNavigation.ConteudoAtual))
            {
                ConteudoAtual = FinancasNavigation.ConteudoAtual;
            }
        };

        InvestimentosNavigation.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(InvestimentosNavigation.ConteudoAtual))
            {
                ConteudoAtual = InvestimentosNavigation.ConteudoAtual;
            }
        };
    }
}

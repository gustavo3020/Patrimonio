using CommunityToolkit.Mvvm.ComponentModel;

namespace Patrimonio.Wpf.Core.ViewModels;

/// <summary>
/// Define o comportamento e o estado comuns aos ViewModels da aplicação.
/// </summary>
public abstract partial class BaseViewModel : ObservableObject
{
    /// <summary>
    /// Obtém o título apresentado pela tela associada ao ViewModel.
    /// </summary>
    public abstract string Titulo { get; }

    /// <summary>
    /// Indica se o ViewModel está executando uma operação assíncrona.
    /// </summary>
    [ObservableProperty] protected partial bool Carregando { get; set; }
}

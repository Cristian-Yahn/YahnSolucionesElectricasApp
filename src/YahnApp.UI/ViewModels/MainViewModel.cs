using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace YahnApp.UI.ViewModels;

public partial class MainViewModel : ViewModelBase
{   
    public readonly ClientesViewModel _clientes;

    [ObservableProperty] private ViewModelBase? _pantallaActual;

    public MainViewModel(ClientesViewModel clientes)
    {
        _clientes = clientes;

        PantallaActual = _clientes;
    }
    
    [RelayCommand]
    public void IrAClientes() => PantallaActual = _clientes;
}

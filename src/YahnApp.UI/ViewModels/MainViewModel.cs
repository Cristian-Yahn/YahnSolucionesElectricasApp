using CommunityToolkit.Mvvm.ComponentModel;

namespace YahnApp.UI.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ClientesViewModel Clientes { get; }

    public MainViewModel(ClientesViewModel clientes)
    {
        Clientes = clientes;
    }
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";
}

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FrutyPack.Views;

namespace FrutyPack.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _email = string.Empty;
    
    [ObservableProperty] 
    private string _password  = string.Empty;
    
    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private object _currentView;

    public MainViewModel()
    {
        _currentView = this;
    }
    
    [RelayCommand]
    private void EnterMenu()
    {
        if (string.IsNullOrWhiteSpace(_email) || string.IsNullOrWhiteSpace(_password))
        {
            _errorMessage = "Ingresa un email y/0 password no vacios.";
            return;
        }
        
        _errorMessage = string.Empty;
        CurrentView = new MenuView();
    }
}
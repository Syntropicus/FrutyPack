using System.Text.RegularExpressions;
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
            ErrorMessage = "Ingresa un email y/o password no vacíos.";
            return;
        }
        
        if (!Regex.IsMatch(_email, RegexValidations.Email) || 
            !Regex.IsMatch(_password, RegexValidations.Password))
        {
            ErrorMessage = "Ingrese un email y/o password válidos.";
            return;
        }
        
        ErrorMessage = string.Empty;
        CurrentView = new MenuView();
    }
}
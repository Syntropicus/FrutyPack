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
    private string _errorMessageEmail = string.Empty;
    
    [ObservableProperty]
    private string _errorMessagePassword = string.Empty;

    [ObservableProperty]
    private object _currentView;

    public MainViewModel()
    {
        _currentView = this;
    }
    
    [RelayCommand]
    private void EnterMenu()
    {
        bool isEmailEmpty = string.IsNullOrWhiteSpace(_email);
        bool isPasswordEmpty = string.IsNullOrWhiteSpace(_password);
        bool isInvalidEmail = !Regex.IsMatch(_email, RegexValidations.Email);
        bool isInvalidPassword = !Regex.IsMatch(_password, RegexValidations.Password);
        bool isNotFound;
        
        bool isSomethingWrong = isEmailEmpty || isPasswordEmpty || isInvalidEmail || isInvalidPassword;
        
        ErrorMessageEmail = string.Empty;
        ErrorMessagePassword = string.Empty;
        
        if (isInvalidEmail) { ErrorMessageEmail = "Ingresa un Email válido.";}
        if (isInvalidPassword) { ErrorMessagePassword = "Ingresa un Password válido.";}
        
        if (isEmailEmpty) { ErrorMessageEmail = "Ingresa un Email no vacío.";}
        if (isPasswordEmpty) { ErrorMessagePassword = "Ingresa un Password no vacío.";}
        
        if (isSomethingWrong) {return;}
        
        CurrentView = new MenuView();
    }
}
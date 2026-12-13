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
        
        bool isSomethingWrong = isEmailEmpty || isPasswordEmpty || isInvalidEmail || isInvalidPassword;
        
        
        if (isEmailEmpty) { ErrorMessageEmail = "Ingresa un Email no Vacio";}
        if (isEmailEmpty) { ErrorMessagePassword = "Ingresa un Password no Vacio";}
        
        if (isInvalidEmail) { ErrorMessageEmail = "Ingresa un Email valido";}
        if (isInvalidPassword) { ErrorMessagePassword = "Ingresa un Password valido";}
        
        
        if (isSomethingWrong) {return;}
        
        ErrorMessageEmail = string.Empty;
        ErrorMessagePassword = string.Empty;
        CurrentView = new MenuView();
    }
}
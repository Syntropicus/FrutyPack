using System;
using System.Collections.ObjectModel;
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
    
    public ObservableCollection<User> UsersList { get; } = new();
    public ObservableCollection<Fruit> FruitsList { get; } = new();
    public ObservableCollection<Transaction> TransactionsList { get; } = new();

    
    public MainViewModel()
    {
        _currentView = this;
        CurrentView = new MenuView();
    }
    // [ COMANDOS PARA NAVEGAR ENTRE VENTANAS ]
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

    [RelayCommand]
    private void AccessUsers() {
        bool admin = true;
        
        if (!admin) {
            CurrentView = new UsersView();
            return;
        }
        UsersList.Clear();
        AddUser(1, Email, Password, "Cachitopro", 0);
        AddUser(2, Email, Password, "Cachitopro", 0);
        AddUser(3, Email, Password, "Cachitopro", 0);
        CurrentView = new UsersAdminView();
    }
    
    [RelayCommand]
    private void AccessTransactions() {
        
        TransactionsList.Clear();
        AddTransaction(1, 1000.0f,
            new DateOnly(2026,12,13),
            new TimeOnly(2,23,10));
        AddTransaction(1, -3299.0f,
            new DateOnly(2026,12,13),
            new TimeOnly(7,7,7));
        CurrentView = new TransactionsView();
    }
    
    [RelayCommand]
    private void AccessFruits() {
        
        FruitsList.Clear();
        AddFruit(1, "Manzana", 10, 100.0f);
        AddFruit(2, "Manzene", 32, 100.0f);
        AddFruit(3, "Mandarina", 0, 200.0f);
        AddFruit(1, "Manzana", 10, 100.0f);
        AddFruit(2, "Manzene", 32, 100.0f);
        AddFruit(3, "Mandarina", 0, 200.0f);
        AddFruit(1, "Manzana", 10, 100.0f);
        AddFruit(2, "Manzene", 32, 100.0f);
        AddFruit(3, "Mandarina", 0, 200.0f);
        AddFruit(1, "Manzana", 10, 100.0f);
        AddFruit(2, "Manzene", 32, 100.0f);
        AddFruit(1, "Manzana", 10, 100.0f);
        AddFruit(2, "Manzene", 32, 100.0f);
        AddFruit(3, "Mandarina", 0, 200.0f);
        AddFruit(3, "Mandarina", 0, 200.0f);
        AddFruit(1, "Manzana", 10, 100.0f);
        AddFruit(2, "Manzene", 32, 100.0f);
        AddFruit(3, "Mandarina", 0, 200.0f);
        AddFruit(1, "Manzana", 10, 100.0f);
        AddFruit(2, "Manzene", 32, 100.0f);
        AddFruit(3, "Mandarina", 0, 200.0f);
        AddFruit(1, "Manzana", 10, 100.0f);
        AddFruit(2, "Manzene", 32, 100.0f);
        AddFruit(3, "Mandarina", 0, 200.0f);
        AddFruit(1, "Manzana", 10, 100.0f);
        AddFruit(2, "Manzene", 32, 100.0f);
        AddFruit(3, "Mandarina", 0, 200.0f);
        CurrentView = new FruitsView();
    }
    
    // [ MANEJO DE USUARIOS ]
    public void AddUser(int id, string email, string password, string username, byte admin) {
        UsersList.Add(new User() {
            Id_Usuario = id,
            Correo = email,
            PasswordHash = password,
            Usuario = username,
            Administrador = admin
        });
    }
    
    // [ MANEJO DE FRUTAS ]
    public void AddFruit(int id, string nombre, int existencias, float precio) {
        FruitsList.Add(new Fruit() {
            Id_Fruta = id,
            Nombre_Fruta = nombre,
            Existencias = existencias,
            Precio_Caja = precio
        });
    }
    
    // [ MANEJO DE TRANSACCIONES ]
    public void AddTransaction(int id, float dinero, DateOnly fecha, TimeOnly hora) {
        TransactionsList.Add(new Transaction() {
            Id_Transaccion = id,
            Cantidad = dinero,
            Fecha = fecha,
            Hora = hora
        });
    }
}
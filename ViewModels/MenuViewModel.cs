namespace FrutyPack.ViewModels;

public class MenuViewModel(string email) : ViewModelBase
{
    public string Greeting { get; } = $"Hola, {email} - Pantalla de Menus";
}
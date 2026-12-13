namespace FrutyPack.ViewModels;

public class MenuViewModel(string mail) : ViewModelBase
{
    public string Greeting { get; } = $"Hola, {mail} - Pantalla de Menus";
}
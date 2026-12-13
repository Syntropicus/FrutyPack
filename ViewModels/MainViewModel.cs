using CommunityToolkit.Mvvm.ComponentModel;

namespace FrutyPack.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Look on my works, ye mighty, and despair!";
}
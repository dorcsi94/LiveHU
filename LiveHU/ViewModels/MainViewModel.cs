using CommunityToolkit.Mvvm.ComponentModel;

namespace LiveHU.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string applicationTitle = "LiveHU";

    [ObservableProperty]
    private bool overlayEnabled = false;

    [ObservableProperty]
    private string status = "Készen áll";
}
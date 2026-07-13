using CommunityToolkit.Mvvm.ComponentModel;

namespace NovaEdge.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _title = "NovaEdge";
}
using System.Windows;
using NovaEdge.ViewModels;

namespace NovaEdge.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new MainViewModel();
    }
}
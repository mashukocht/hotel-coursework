using Avalonia.Controls;
using Hotel.PL.ViewModels;

namespace Hotel.PL;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // Говорим окну, что его мозг — это MainWindowViewModel
        DataContext = new MainWindowViewModel();
    }
}
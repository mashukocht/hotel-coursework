using Avalonia.Controls;
using Hotel.DAL.Data;
using Hotel.PL.ViewModels;

namespace Hotel.PL;

public partial class MainWindow : Window
{
    public MainWindow(HotelContext context)
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel(context);
    }
}
using Avalonia.Controls;
using Hotel.BLL.Services;
using Hotel.DAL.Data;
using Hotel.PL.ViewModels;

namespace Hotel.PL.Views;

public partial class LoginWindow : Window
{
    public LoginWindow() { InitializeComponent(); }

    public LoginWindow(HotelContext context)
    {
        InitializeComponent();
        var vm = new LoginViewModel();
        DataContext = vm;

        vm.OnLoginSuccess += () =>
        {
            var bookingService = new BookingService(context);
            var mainWindow = new MainWindow(context, bookingService);
            mainWindow.Show();
            this.Close();
        };
    }
}
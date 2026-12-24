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
            var guestService = new GuestService(context);
            var roomService = new RoomService(context);
            var cleaningService = new CleaningService(context);
            var reportService = new ReportService(context);
            var mainWindow = new MainWindow(context, bookingService, guestService, roomService, cleaningService, reportService);
            mainWindow.Show();
            this.Close();
        };
    }
}
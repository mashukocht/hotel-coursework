using Avalonia.Controls;
using Hotel.DAL.Data;
using Hotel.PL.ViewModels;
using Hotel.BLL.Services;

namespace Hotel.PL;

public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); }

    public MainWindow(HotelContext context, IBookingService bookingService, IGuestService guestService, IRoomService roomService)
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel(context, bookingService, guestService, roomService);
    }
}
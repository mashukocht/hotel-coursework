using Avalonia.Controls;
using Hotel.DAL.Data;
using Hotel.PL.ViewModels;
using Hotel.Interfaces.Services;

namespace Hotel.PL;

public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); }

    public MainWindow(
        HotelContext context,
        IBookingService bookingService,
        IGuestService guestService,
        IRoomService roomService,
        ICleaningService cleaningService,
        IReportService reportService)
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel(context, bookingService, guestService, roomService, cleaningService, reportService);
    }
}
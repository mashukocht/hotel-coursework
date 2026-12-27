using Avalonia.Controls;
using Hotel.BLL.Services;
using Hotel.PL.ViewModels;
using Hotel.Interfaces.Services;

namespace Hotel.PL.Views;

public partial class BookingDetailsWindow : Window
{
    public BookingDetailsWindow() { InitializeComponent(); }

    public BookingDetailsWindow(IBookingService bookingService, int bookingId)
    {
        InitializeComponent();
        DataContext = new BookingDetailsViewModel(bookingService, bookingId);
    }
}
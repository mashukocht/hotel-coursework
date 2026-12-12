using Avalonia.Controls;
using Hotel.DAL.Data;
using Hotel.PL.ViewModels;

namespace Hotel.PL.Views;

public partial class BookingDetailsWindow : Window
{
    public BookingDetailsWindow() { InitializeComponent(); }

    public BookingDetailsWindow(HotelContext context, int bookingId)
    {
        InitializeComponent();
        DataContext = new BookingDetailsViewModel(context, bookingId);
    }
}
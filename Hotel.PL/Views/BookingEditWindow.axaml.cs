using Avalonia.Controls;
using Hotel.BLL.Services;
using Hotel.PL.ViewModels;
using Hotel.Interfaces.Services;

namespace Hotel.PL.Views;

public partial class BookingEditWindow : Window
{
    public BookingEditWindow() { InitializeComponent(); }

    public BookingEditWindow(IBookingService bookingService)
    {
        InitializeComponent();
        var vm = new BookingEditViewModel(bookingService);
        DataContext = vm;
        vm.OnBookingCreated += () => Close();
    }
}
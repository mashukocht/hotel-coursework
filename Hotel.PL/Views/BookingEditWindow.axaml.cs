using Avalonia.Controls;
using Hotel.DAL.Data;
using Hotel.PL.ViewModels;

namespace Hotel.PL.Views;

public partial class BookingEditWindow : Window
{
    public BookingEditWindow() { InitializeComponent(); }

    public BookingEditWindow(HotelContext context)
    {
        InitializeComponent();
        var vm = new BookingEditViewModel(context);
        DataContext = vm;
        
        // Закрываем окно после успешного сохранения
        vm.OnBookingCreated += () => Close();
    }
}
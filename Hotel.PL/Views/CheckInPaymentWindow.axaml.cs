using Avalonia.Controls;
using Hotel.Interfaces.DTO;
using Hotel.PL.ViewModels;

namespace Hotel.PL.Views;

public partial class CheckInPaymentWindow : Window
{
    public CheckInPaymentWindow() { InitializeComponent(); }

    public CheckInPaymentWindow(BookingDto bookingDto)
    {
        InitializeComponent();
        var vm = new CheckInPaymentViewModel(bookingDto);
        DataContext = vm;
        
        // Закрываем окно при подтверждении оплаты
        vm.OnPaymentConfirmed += () => Close(true);
        vm.OnCancelled += () => Close(false);
    }
}
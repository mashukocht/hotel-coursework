using Avalonia.Controls;
using Hotel.DAL.Data;
using Hotel.Interfaces.DTO;
using Hotel.PL.ViewModels;

namespace Hotel.PL.Views;

public partial class GuestEditWindow : Window
{
    public GuestEditWindow() { InitializeComponent(); }

    public GuestEditWindow(HotelContext context, GuestDto? editingGuest = null)
    {
        InitializeComponent();
        var vm = new GuestEditViewModel(context, editingGuest);
        DataContext = vm;
        vm.OnGuestCreated += () => Close();
    }
}
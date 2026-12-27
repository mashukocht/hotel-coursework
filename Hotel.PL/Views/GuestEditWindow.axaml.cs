using Avalonia.Controls;
using Hotel.BLL.Services;
using Hotel.Interfaces.DTO;
using Hotel.PL.ViewModels;
using Hotel.Interfaces.Services;

namespace Hotel.PL.Views;

public partial class GuestEditWindow : Window
{
    public GuestEditWindow() { InitializeComponent(); }

    public GuestEditWindow(IGuestService guestService, GuestDto? editingGuest = null)
    {
        InitializeComponent();
        var vm = new GuestEditViewModel(guestService, editingGuest);
        DataContext = vm;
        vm.OnGuestCreated += () => Close();
    }
}
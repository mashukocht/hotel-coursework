using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.BLL.Services;
using Hotel.Interfaces.DTO;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Hotel.Interfaces.Services;

namespace Hotel.PL.ViewModels;

public partial class BookingDetailsViewModel : ObservableObject
{
    private readonly IBookingService _bookingService;
    private readonly int _bookingId;

    [ObservableProperty] private string _guestName = "";
    [ObservableProperty] private string _guestPhone = "";
    [ObservableProperty] private string _roomNumber = "";
    [ObservableProperty] private string _roomTypeName = "";
    [ObservableProperty] private string _datesInfo = "";
    [ObservableProperty] private decimal _totalPrice;
    [ObservableProperty] private string _status = "";

    public ObservableCollection<ServiceDetailDto> Services { get; } = new();

    public BookingDetailsViewModel(IBookingService bookingService, int bookingId)
    {
        _bookingService = bookingService;
        _bookingId = bookingId;
        _ = LoadDetailsAsync();
    }

    private async Task LoadDetailsAsync()
    {
        var dto = await _bookingService.GetBookingDetailsAsync(_bookingId);
        if (dto == null) return;

        GuestName = dto.GuestName;
        GuestPhone = dto.GuestPhone;
        RoomNumber = dto.RoomNumber;
        RoomTypeName = dto.RoomTypeName;
        DatesInfo = $"{dto.CheckInDate:dd.MM.yyyy} — {dto.CheckOutDate:dd.MM.yyyy}";
        TotalPrice = dto.TotalPrice;
        Status = dto.Status;

        Services.Clear();
        foreach (var s in dto.Services) Services.Add(s);
    }

    [RelayCommand]
    private void Close()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            foreach (var window in desktop.Windows)
            {
                if (window.DataContext == this)
                {
                    window.Close();
                    break;
                }
            }
        }
    }
}
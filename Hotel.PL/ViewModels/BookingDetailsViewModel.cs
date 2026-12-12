using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class BookingDetailsViewModel : ObservableObject
{
    private readonly HotelContext _context;
    private readonly int _bookingId;

    [ObservableProperty] private string _guestName = "";
    [ObservableProperty] private string _guestPhone = "";
    [ObservableProperty] private string _roomNumber = "Не назначен";
    [ObservableProperty] private string _roomTypeName = "";
    [ObservableProperty] private string _datesInfo = "";
    [ObservableProperty] private decimal _totalPrice;
    [ObservableProperty] private string _status = "";

    public ObservableCollection<ServiceDetailDto> Services { get; } = new();

    public BookingDetailsViewModel(HotelContext context, int bookingId)
    {
        _context = context;
        _bookingId = bookingId;
        _ = LoadDetailsAsync();
    }

    private async Task LoadDetailsAsync()
    {
        var booking = await _context.Bookings
            .Include(b => b.Guest)
            .Include(b => b.Room)
            .ThenInclude(r => r!.RoomType)
            .Include(b => b.BookingServices)
            .ThenInclude(bs => bs.Service)
            .FirstOrDefaultAsync(b => b.BookingId == _bookingId);

        if (booking == null) return;

        GuestName = booking.Guest?.FullName ?? "—";
        GuestPhone = booking.Guest?.Phone ?? "—";
        RoomNumber = booking.Room?.RoomNumber ?? "Не назначен";
        RoomTypeName = booking.Room?.RoomType?.Name ?? "Не указан";
        DatesInfo = $"{booking.CheckInDate:dd.MM.yyyy} — {booking.CheckOutDate:dd.MM.yyyy}";
        TotalPrice = booking.TotalPrice;
        Status = TranslateStatus(booking.Status);

        Services.Clear();
        if (booking.BookingServices != null)
        {
            foreach (var bs in booking.BookingServices)
            {
                Services.Add(new ServiceDetailDto
                {
                    Name = bs.Service?.Name ?? "",
                    Quantity = bs.Quantity,
                    TotalPrice = bs.TotalPrice
                });
            }
        }
    }

    private static string TranslateStatus(Hotel.DomainModel.Enums.BookingStatus status) => status switch
    {
        Hotel.DomainModel.Enums.BookingStatus.Booked => "Забронирован",
        Hotel.DomainModel.Enums.BookingStatus.CheckedIn => "Заселен",
        Hotel.DomainModel.Enums.BookingStatus.CheckedOut => "Выехал",
        Hotel.DomainModel.Enums.BookingStatus.Cancelled => "Отменен",
        _ => status.ToString()
    };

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

// DTO для услуг в деталях
public class ServiceDetailDto
{
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
}
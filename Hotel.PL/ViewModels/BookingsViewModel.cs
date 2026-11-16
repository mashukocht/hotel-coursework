using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Hotel.DomainModel.Enums;
using Hotel.Interfaces.DTO;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class BookingsViewModel : ObservableObject
{
    private readonly HotelContext _context;

    public ObservableCollection<BookingDto> Bookings { get; } = new();

    public BookingsViewModel(HotelContext context)
    {
        _context = context;
    }

    [RelayCommand]
    public async Task LoadBookingsAsync()
    {
        Bookings.Clear();
        
        var bookingsFromDb = await _context.Bookings
            .OrderByDescending(b => b.CheckInDate)
            .Select(b => new BookingDto
            {
                BookingId = b.BookingId,
                GuestName = b.Guest != null ? b.Guest.FullName : "",
                RoomNumber = b.Room != null ? b.Room.RoomNumber : "",
                CheckInDate = b.CheckInDate,
                CheckOutDate = b.CheckOutDate,
                Status = TranslateStatus(b.Status),
                TotalPrice = b.TotalPrice
            })
            .ToListAsync();

        foreach (var booking in bookingsFromDb)
        {
            Bookings.Add(booking);
        }
    }

    private static string TranslateStatus(BookingStatus status) => status switch
    {
        BookingStatus.Booked => "Забронирован",
        BookingStatus.CheckedIn => "Заселен",
        BookingStatus.CheckedOut => "Выехал",
        BookingStatus.Cancelled => "Отменен",
        _ => status.ToString()
    };

        [RelayCommand]
    private async Task CreateBookingAsync()
    {
        // Находим текущее окно (костыль для Avalonia, чтобы открыть диалог)
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new Views.BookingEditWindow(_context);
            await window.ShowDialog(desktop.MainWindow!);
            await LoadBookingsAsync(); // Обновляем список после закрытия окна
        }
    }
}
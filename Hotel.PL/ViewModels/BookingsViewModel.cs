using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Hotel.DomainModel.Enums;
using Hotel.Interfaces.DTO;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System;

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

    [RelayCommand]
    private async Task CheckInAsync(BookingDto? bookingDto)
    {
        if (bookingDto == null) return;
        
        try
        {
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.BookingId == bookingDto.BookingId);
                
            if (booking == null) return;

            // Конвертируем даты в UTC для Postgres
            var checkIn = DateTime.SpecifyKind(booking.CheckInDate, DateTimeKind.Utc);
            var checkOut = DateTime.SpecifyKind(booking.CheckOutDate, DateTimeKind.Utc);

            // Ищем первый свободный ЧИСТЫЙ номер нужного типа на эти даты
            var room = await _context.Rooms
                .Where(r => r.TypeId == booking.RoomTypeId)
                .Where(r => r.OccupancyStatus != RoomStatus.Repair && r.CleanStatus == CleanStatus.Clean)
                .Where(r => !_context.Bookings.Any(b =>
                    b.RoomId == r.RoomId &&
                    b.Status != BookingStatus.Cancelled &&
                    b.CheckInDate < checkOut && b.CheckOutDate > checkIn))
                .FirstOrDefaultAsync();

            if (room == null)
            {
                // Вместо вылета приложения — просто выводим сообщение в консоль
                System.Console.WriteLine("ОШИБКА: Нет свободных чистых номеров данного типа на выбранные даты!");
                return;
            }

            // Привязываем номер к брони и заселяем
            booking.RoomId = room.RoomId;
            booking.Status = BookingStatus.CheckedIn;
            room.OccupancyStatus = RoomStatus.Occupied;
            
            await _context.SaveChangesAsync();
            await LoadBookingsAsync();
        }
        catch (Exception ex)
        {
            // Если что-то пошло не так — показываем ошибку, но приложение не падает
            System.Console.WriteLine($"Ошибка при заселении: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task CheckOutAsync(BookingDto? bookingDto)
    {
        if (bookingDto == null) return;
        
        var booking = await _context.Bookings
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.BookingId == bookingDto.BookingId);
            
        if (booking == null || booking.Room == null) return;

        booking.Status = BookingStatus.CheckedOut;
        
        // После выезда номер становится свободным, но грязным
        booking.Room.OccupancyStatus = RoomStatus.Free;
        booking.Room.CleanStatus = CleanStatus.Dirty;
        
        await _context.SaveChangesAsync();
        await LoadBookingsAsync();
    }

    [RelayCommand]
    private async Task CreateBookingAsync()
    {
        var mainWindow = Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.Windows.FirstOrDefault(w => w.IsActive) ?? desktop.MainWindow
            : null;

        if (mainWindow != null)
        {
            var window = new Views.BookingEditWindow(_context);
            await window.ShowDialog(mainWindow);
            await LoadBookingsAsync(); 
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
}
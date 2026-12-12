using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Hotel.DomainModel.Enums;
using Hotel.Interfaces.DTO;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class BookingsViewModel : ObservableObject
{
    private readonly HotelContext _context;

    public ObservableCollection<BookingDto> Bookings { get; } = new();

    [ObservableProperty] private string _searchText = "";
    [ObservableProperty] private int _selectedFilterIndex = 0; // 0 - Все, 1 - Забронированы, 2 - Заселены, 3 - Выехали

    public BookingsViewModel(HotelContext context)
    {
        _context = context;
    }

    partial void OnSearchTextChanged(string value) => _ = LoadBookingsAsync();
    partial void OnSelectedFilterIndexChanged(int value) => _ = LoadBookingsAsync();

    [RelayCommand]
    public async Task LoadBookingsAsync()
    {
        Bookings.Clear();
        
        var query = _context.Bookings
            .Include(b => b.Guest)
            .Include(b => b.Room)
            .AsQueryable();

        // Поиск по ФИО или номеру комнаты
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            query = query.Where(b => (b.Guest != null && b.Guest.FullName.ToLower().Contains(search)) ||
                                     (b.Room != null && b.Room.RoomNumber.ToLower().Contains(search)));
        }

        // Фильтр по статусу
        switch (SelectedFilterIndex)
        {
            case 1: query = query.Where(b => b.Status == BookingStatus.Booked); break;
            case 2: query = query.Where(b => b.Status == BookingStatus.CheckedIn); break;
            case 3: query = query.Where(b => b.Status == BookingStatus.CheckedOut); break;
            case 4: query = query.Where(b => b.Status == BookingStatus.Cancelled); break;
        }

        var bookingsFromDb = await query
            .OrderByDescending(b => b.CheckInDate)
            .Select(b => new BookingDto
            {
                BookingId = b.BookingId,
                GuestName = b.Guest != null ? b.Guest.FullName : "",
                RoomNumber = b.Room != null ? b.Room.RoomNumber : "—",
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
    private async Task CancelBookingAsync(BookingDto? bookingDto)
    {
        if (bookingDto == null) return;

        var booking = await _context.Bookings.FindAsync(bookingDto.BookingId);
        if (booking != null && booking.Status == BookingStatus.Booked)
        {
            booking.Status = BookingStatus.Cancelled;
            await _context.SaveChangesAsync();
            await LoadBookingsAsync();
        }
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

    [RelayCommand]
    private async Task CheckInAsync(BookingDto? bookingDto)
    {
        if (bookingDto == null) return;
        
        // 1. Открываем окно оплаты
        var mainWindow = Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.Windows.FirstOrDefault(w => w.IsActive) ?? desktop.MainWindow
            : null;

        if (mainWindow == null) return;

        var paymentWindow = new Views.CheckInPaymentWindow(bookingDto);
        var result = await paymentWindow.ShowDialog<bool>(mainWindow);

        // 2. Если оплата не подтверждена — выходим
        if (!result) return;

        // 3. Выполняем заселение
        try
        {
            var booking = await _context.Bookings
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.BookingId == bookingDto.BookingId);
                
            if (booking == null) return;

            // Проверка на грязный номер (если номер уже назначен)
            if (booking.Room != null && booking.Room.CleanStatus == CleanStatus.Dirty)
            {
                System.Console.WriteLine("ОШИБКА: Нельзя заселить в грязный номер!");
                return;
            }

            var checkIn = DateTime.SpecifyKind(booking.CheckInDate, DateTimeKind.Utc);
            var checkOut = DateTime.SpecifyKind(booking.CheckOutDate, DateTimeKind.Utc);

            // Ищем первый свободный чистый номер нужного типа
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
                System.Console.WriteLine("ОШИБКА: Нет свободных чистых номеров данного типа!");
                return;
            }

            booking.RoomId = room.RoomId;
            booking.Status = BookingStatus.CheckedIn;
            room.OccupancyStatus = RoomStatus.Occupied;
            
            await _context.SaveChangesAsync();
            await LoadBookingsAsync();
        }
        catch (Exception ex)
        {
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
        booking.Room.OccupancyStatus = RoomStatus.Free;
        booking.Room.CleanStatus = CleanStatus.Dirty;
        
        await _context.SaveChangesAsync();
        await LoadBookingsAsync();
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
    private async Task ShowBookingDetailsAsync(BookingDto? bookingDto)
    {
        if (bookingDto == null) return;

        var mainWindow = Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.Windows.FirstOrDefault(w => w.IsActive) ?? desktop.MainWindow
            : null;

        if (mainWindow != null)
        {
            var window = new Views.BookingDetailsWindow(_context, bookingDto.BookingId);
            await window.ShowDialog(mainWindow);
        }
    }
}
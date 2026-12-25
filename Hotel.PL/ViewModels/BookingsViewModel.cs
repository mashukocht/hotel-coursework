using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.BLL.Services;
using Hotel.DAL.Data;
using Hotel.Interfaces.DTO;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class BookingsViewModel : ObservableObject
{
    private readonly HotelContext _context;
    private readonly IBookingService _bookingService;

    public ObservableCollection<BookingDto> Bookings { get; } = new();

    [ObservableProperty] private string _searchText = "";
    [ObservableProperty] private int _selectedFilterIndex = 0;

    public BookingsViewModel(HotelContext context, IBookingService bookingService)
    {
        _context = context;
        _bookingService = bookingService;
    }

    partial void OnSearchTextChanged(string value) => _ = LoadBookingsAsync();
    partial void OnSelectedFilterIndexChanged(int value) => _ = LoadBookingsAsync();

    [RelayCommand]
    public async Task LoadBookingsAsync()
    {
        try
        {
            Bookings.Clear();

            var allBookings = await _bookingService.GetAllBookingsAsync();

            var filtered = allBookings.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var search = SearchText.ToLower();
                filtered = filtered.Where(b => b.GuestName.ToLower().Contains(search) ||
                                               b.RoomNumber.ToLower().Contains(search));
            }

            switch (SelectedFilterIndex)
            {
                case 1: filtered = filtered.Where(b => b.Status == "Забронирован"); break;
                case 2: filtered = filtered.Where(b => b.Status == "Заселен"); break;
                case 3: filtered = filtered.Where(b => b.Status == "Выехал"); break;
                case 4: filtered = filtered.Where(b => b.Status == "Отменен"); break;
            }

            foreach (var booking in filtered)
            {
                Bookings.Add(booking);
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Ошибка загрузки броней: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task CancelBookingAsync(BookingDto? bookingDto)
    {
        if (bookingDto == null) return;
        try
        {
            await _bookingService.CancelBookingAsync(bookingDto.BookingId);
            await LoadBookingsAsync();
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Ошибка отмены брони: {ex.Message}");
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
            var window = new Views.BookingEditWindow(_bookingService);
            await window.ShowDialog(mainWindow);
            await LoadBookingsAsync();
        }
    }

    [RelayCommand]
    private async Task CheckInAsync(BookingDto? bookingDto)
    {
        if (bookingDto == null) return;

        var mainWindow = Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.Windows.FirstOrDefault(w => w.IsActive) ?? desktop.MainWindow
            : null;

        if (mainWindow == null) return;

        var paymentWindow = new Views.CheckInPaymentWindow(bookingDto);
        var result = await paymentWindow.ShowDialog<bool>(mainWindow);

        if (!result) return;

        try
        {
            await _bookingService.CheckInAsync(bookingDto.BookingId);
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

        try
        {
            await _bookingService.CheckOutAsync(bookingDto.BookingId);
            await LoadBookingsAsync();
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Ошибка при выселении: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ShowBookingDetailsAsync(BookingDto? bookingDto)
    {
        if (bookingDto == null) return;

        var mainWindow = Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.Windows.FirstOrDefault(w => w.IsActive) ?? desktop.MainWindow
            : null;

        if (mainWindow != null)
        {
            var window = new Views.BookingDetailsWindow(_bookingService, bookingDto.BookingId);
            await window.ShowDialog(mainWindow);
        }
    }
}
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using Hotel.DomainModel.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class BookingEditViewModel : ObservableObject
{
    private readonly HotelContext _context;

    // Списки для выпадающих меню
    public ObservableCollection<Guest> Guests { get; } = new();
    public ObservableCollection<Room> Rooms { get; } = new();

    // Выбранные значения
    [ObservableProperty]
    private Guest? _selectedGuest;

    [ObservableProperty]
    private Room? _selectedRoom;

    [ObservableProperty]
    private DateTimeOffset? _checkInDate = DateTimeOffset.Now;

    [ObservableProperty]
    private DateTimeOffset? _checkOutDate = DateTimeOffset.Now.AddDays(1);

    // Результаты
    [ObservableProperty]
    private decimal _totalPrice;

    [ObservableProperty]
    private string _errorMessage = "";

    [ObservableProperty]
    private bool _isRoomAvailable = true;

    public event Action? OnBookingCreated;

    public BookingEditViewModel(HotelContext context)
    {
        _context = context;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var guests = await _context.Guests.ToListAsync();
        foreach (var g in guests) Guests.Add(g);

        var rooms = await _context.Rooms.Include(r => r.RoomType).ToListAsync();
        foreach (var r in rooms) Rooms.Add(r);
    }

    // Этот метод срабатывает, когда меняется номер, дата заезда или выезда
    partial void OnSelectedRoomChanged(Room? value) => UpdatePriceAndAvailability();
    partial void OnCheckInDateChanged(DateTimeOffset? value) => UpdatePriceAndAvailability();
    partial void OnCheckOutDateChanged(DateTimeOffset? value) => UpdatePriceAndAvailability();

    private async void UpdatePriceAndAvailability()
    {
        if (SelectedRoom == null || CheckInDate == null || CheckOutDate == null)
            return;

        var checkIn = DateTime.SpecifyKind(CheckInDate.Value.DateTime.Date, DateTimeKind.Utc);
        var checkOut = DateTime.SpecifyKind(CheckOutDate.Value.DateTime.Date, DateTimeKind.Utc);

        if (checkOut <= checkIn)
        {
            ErrorMessage = "Дата выезда должна быть позже даты заезда.";
            IsRoomAvailable = false;
            TotalPrice = 0;
            return;
        }

        try
        {
            // 1. Проверка пересечения дат
            bool isBusy = await _context.Bookings.AnyAsync(b =>
                b.RoomId == SelectedRoom.RoomId &&
                b.Status != BookingStatus.Cancelled &&
                b.CheckInDate < checkOut && b.CheckOutDate > checkIn);

            IsRoomAvailable = !isBusy;
            ErrorMessage = isBusy ? "Этот номер уже занят на выбранные даты!" : "";

            // 2. Расчет стоимости
            int nights = (checkOut - checkIn).Days;
            decimal pricePerNight = SelectedRoom.RoomType?.PricePerNight ?? 0;
            TotalPrice = nights * pricePerNight;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка проверки: {ex.Message}";
            IsRoomAvailable = false;
            TotalPrice = 0;
        }
    }

    [RelayCommand]
    private async Task SaveBookingAsync()
    {
        if (SelectedGuest == null || SelectedRoom == null || !IsRoomAvailable)
            return;

        var booking = new Booking
        {
            GuestId = SelectedGuest.GuestId,
            RoomId = SelectedRoom.RoomId,
            CheckInDate = DateTime.SpecifyKind(CheckInDate!.Value.DateTime.Date, DateTimeKind.Utc),
            CheckOutDate = DateTime.SpecifyKind(CheckOutDate!.Value.DateTime.Date, DateTimeKind.Utc),
            Status = BookingStatus.Booked,
            TotalPrice = TotalPrice,
            GuestsCount = 1,
            UserId = 1 // Пока хардкод, потом возьмем из авторизации
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        OnBookingCreated?.Invoke();
    }

        [RelayCommand]
    private void Close()
    {
        // Закрываем текущее окно
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Находим окно, в котором находится эта ViewModel, и закрываем его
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
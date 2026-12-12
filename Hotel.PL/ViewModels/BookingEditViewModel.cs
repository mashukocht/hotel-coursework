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

    public ObservableCollection<Guest> Guests { get; } = new();
    [ObservableProperty] private Guest? _selectedGuest;

    public ObservableCollection<RoomType> RoomTypes { get; } = new();
    [ObservableProperty] private RoomType? _selectedRoomType;

    [ObservableProperty] private DateTimeOffset? _checkInDate = DateTimeOffset.Now;
    [ObservableProperty] private DateTimeOffset? _checkOutDate = DateTimeOffset.Now.AddDays(1);

    public ObservableCollection<Service> Services { get; } = new();

    [ObservableProperty] private decimal _totalPrice;
    [ObservableProperty] private string _errorMessage = "";
    [ObservableProperty] private bool _isRoomAvailable = true;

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

        var types = await _context.RoomTypes.ToListAsync();
        foreach (var t in types) RoomTypes.Add(t);

        var services = await _context.Services.ToListAsync();
        foreach (var s in services) 
        {
            s.IsSelected = false;
            s.IsPerDay = s.Name == "Завтрак" || s.Name == "Парковка"; 
            s.DisplayPrice = s.IsPerDay ? $"{s.Price:F0} руб. × 1 дн. = {s.Price:F0} руб." : $"{s.Price:F0} руб.";
            s.PropertyChanged += (sender, args) =>
            {
                if (args.PropertyName == nameof(Service.IsSelected)) UpdatePrice();
            };
            Services.Add(s);
        }
    }

    partial void OnSelectedRoomTypeChanged(RoomType? value) => _ = CheckAvailabilityAsync();
    partial void OnCheckInDateChanged(DateTimeOffset? value) => _ = CheckAvailabilityAsync();
    partial void OnCheckOutDateChanged(DateTimeOffset? value) => _ = CheckAvailabilityAsync();

    private async Task CheckAvailabilityAsync()
    {
        TotalPrice = 0;
        ErrorMessage = "";
        IsRoomAvailable = false;

        if (SelectedRoomType == null || CheckInDate == null || CheckOutDate == null)
            return;

        var checkIn = DateTime.SpecifyKind(CheckInDate.Value.DateTime.Date, DateTimeKind.Utc);
        var checkOut = DateTime.SpecifyKind(CheckOutDate.Value.DateTime.Date, DateTimeKind.Utc);

        if (checkOut <= checkIn)
        {
            ErrorMessage = "Дата выезда должна быть позже даты заезда.";
            return;
        }

        // 1. Сколько физических номеров этого типа есть в отеле
        int totalRooms = await _context.Rooms
            .CountAsync(r => r.TypeId == SelectedRoomType.TypeId && r.OccupancyStatus != RoomStatus.Repair);

        // 2. Сколько активных броней на этот тип уже есть на эти даты
        int bookedRooms = await _context.Bookings
            .CountAsync(b => b.RoomTypeId == SelectedRoomType.TypeId &&
                             b.Status != BookingStatus.Cancelled &&
                             b.CheckInDate < checkOut && b.CheckOutDate > checkIn);

        // 3. Проверяем
        if (bookedRooms >= totalRooms)
        {
            ErrorMessage = $"Нет свободных номеров типа «{SelectedRoomType.Name}» на выбранные даты. (Всего номеров: {totalRooms}, уже забронировано: {bookedRooms})";
            return;
        }

        IsRoomAvailable = true;
        UpdatePrice();
    }

    private void UpdatePrice()
    {
        if (SelectedRoomType == null || CheckInDate == null || CheckOutDate == null)
        {
            TotalPrice = 0;
            return;
        }

        var checkIn = CheckInDate.Value.DateTime.Date;
        var checkOut = CheckOutDate.Value.DateTime.Date;
        int nights = (checkOut - checkIn).Days;
        if (nights <= 0) nights = 0;

        decimal roomPrice = SelectedRoomType.PricePerNight * nights;

        decimal servicesPrice = 0;
        foreach (var service in Services)
        {
            if (service.IsPerDay)
                service.DisplayPrice = $"{service.Price:F0} руб. × {nights} дн. = {service.Price * nights:F0} руб.";
            else
                service.DisplayPrice = $"{service.Price:F0} руб.";

            if (service.IsSelected)
                servicesPrice += service.IsPerDay ? service.Price * nights : service.Price;
        }

        TotalPrice = roomPrice + servicesPrice;
    }

    [RelayCommand]
    private async Task SaveBookingAsync()
    {
        if (SelectedGuest == null || SelectedRoomType == null || !IsRoomAvailable)
            return;

        // 1. Создаем бронь
        var booking = new Booking
        {
            GuestId = SelectedGuest.GuestId,
            RoomId = null, // Номер не назначаем (выдадим при заселении)
            RoomTypeId = SelectedRoomType.TypeId,
            CheckInDate = DateTime.SpecifyKind(CheckInDate!.Value.DateTime.Date, DateTimeKind.Utc),
            CheckOutDate = DateTime.SpecifyKind(CheckOutDate!.Value.DateTime.Date, DateTimeKind.Utc),
            Status = BookingStatus.Booked,
            TotalPrice = TotalPrice,
            GuestsCount = 1,
            UserId = 1
        };

        _context.Bookings.Add(booking);

        // 2. Сохраняем услуги в booking_services
        foreach (var service in Services.Where(s => s.IsSelected))
        {
            var bookingService = new BookingService
            {
                Booking = booking, // Связываем с текущей бронью
                ServiceId = service.ServiceId,
                Quantity = 1, 
                TotalPrice = service.IsPerDay ? service.Price * ((CheckOutDate!.Value.DateTime.Date - CheckInDate!.Value.DateTime.Date).Days) : service.Price
            };
            _context.BookingServices.Add(bookingService);
        }

        await _context.SaveChangesAsync();
        OnBookingCreated?.Invoke();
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
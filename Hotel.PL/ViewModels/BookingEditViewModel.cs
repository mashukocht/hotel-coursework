using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.BLL.Services;
using Hotel.DomainModel.Entities;
using Hotel.Interfaces.DTO;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Hotel.Interfaces.Services;

namespace Hotel.PL.ViewModels;

public partial class BookingEditViewModel : ObservableObject
{
    private readonly IBookingService _bookingService;

    public ObservableCollection<Guest> Guests { get; } = new();
    [ObservableProperty] private Guest? _selectedGuest;

    public ObservableCollection<RoomTypeDto> RoomTypes { get; } = new();
    [ObservableProperty] private RoomTypeDto? _selectedRoomType;

    [ObservableProperty] private DateTimeOffset? _checkInDate = DateTimeOffset.Now;
    [ObservableProperty] private DateTimeOffset? _checkOutDate = DateTimeOffset.Now.AddDays(1);

    public ObservableCollection<Service> Services { get; } = new();

    [ObservableProperty] private decimal _totalPrice;
    [ObservableProperty] private string _errorMessage = "";
    [ObservableProperty] private bool _isRoomAvailable = true;

    public event Action? OnBookingCreated;

    public BookingEditViewModel(IBookingService bookingService)
    {
        _bookingService = bookingService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var guests = await _bookingService.GetAllGuestsAsync();
        foreach (var g in guests) Guests.Add(g);

        // Загружаем ВСЕ типы номеров (без фильтра по доступности)
        var types = await _bookingService.GetAllRoomTypesAsync();
        foreach (var t in types) RoomTypes.Add(t);

        var services = await _bookingService.GetAllServicesAsync();
        foreach (var s in services)
        {
            s.IsSelected = false;
            s.IsPerDay = s.Name == "Завтрак" || s.Name == "Парковка";
            s.DisplayPrice = s.IsPerDay ? $"{s.Price:F0} руб. × 1 дн. = {s.Price:F0} руб." : $"{s.Price:F0} руб.";
            s.PropertyChanged += (sender, args) =>
            {
                if (args.PropertyName == nameof(Service.IsSelected)) _ = UpdatePriceAsync();
            };
            Services.Add(s);
        }
    }

    partial void OnSelectedRoomTypeChanged(RoomTypeDto? value) => _ = CheckAvailabilityAsync();
    partial void OnCheckInDateChanged(DateTimeOffset? value) => _ = CheckAvailabilityAsync();
    partial void OnCheckOutDateChanged(DateTimeOffset? value) => _ = CheckAvailabilityAsync();

    private async Task CheckAvailabilityAsync()
    {
        TotalPrice = 0;
        ErrorMessage = "";
        IsRoomAvailable = false;

        if (SelectedRoomType == null || CheckInDate == null || CheckOutDate == null)
            return;

        var checkIn = CheckInDate.Value.DateTime.Date;
        var checkOut = CheckOutDate.Value.DateTime.Date;

        if (checkOut <= checkIn)
        {
            ErrorMessage = "Дата выезда должна быть позже даты заезда.";
            return;
        }

        bool available = await _bookingService.IsRoomTypeAvailableAsync(SelectedRoomType.RoomTypeId, checkIn, checkOut);
        if (!available)
        {
            ErrorMessage = $"Нет свободных номеров типа «{SelectedRoomType.Name}» на выбранные даты.";
            return;
        }

        IsRoomAvailable = true;
        await UpdatePriceAsync();
    }

    private async Task UpdatePriceAsync()
    {
        if (SelectedRoomType == null || CheckInDate == null || CheckOutDate == null)
        {
            TotalPrice = 0;
            return;
        }

        var checkIn = CheckInDate.Value.DateTime.Date;
        var checkOut = CheckOutDate.Value.DateTime.Date;

        if (checkOut <= checkIn)
        {
            TotalPrice = 0;
            return;
        }

        var selectedServiceIds = Services.Where(s => s.IsSelected).Select(s => s.ServiceId).ToList();

        TotalPrice = await _bookingService.CalculatePriceAsync(
            SelectedRoomType.RoomTypeId, checkIn, checkOut, selectedServiceIds);

        int nights = (checkOut - checkIn).Days;
        foreach (var service in Services)
        {
            if (service.IsPerDay)
                service.DisplayPrice = $"{service.Price:F0} руб. × {nights} дн. = {service.Price * nights:F0} руб.";
            else
                service.DisplayPrice = $"{service.Price:F0} руб.";
        }
    }

    [RelayCommand]
    private async Task SaveBookingAsync()
    {
        if (SelectedGuest == null || SelectedRoomType == null || !IsRoomAvailable) return;

        var selectedServiceIds = Services.Where(s => s.IsSelected).Select(s => s.ServiceId).ToList();

        await _bookingService.CreateBookingAsync(
            SelectedGuest.GuestId,
            SelectedRoomType.RoomTypeId,
            CheckInDate!.Value.DateTime,
            CheckOutDate!.Value.DateTime,
            TotalPrice,
            selectedServiceIds);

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
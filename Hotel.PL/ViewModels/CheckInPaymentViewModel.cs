using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.Interfaces.DTO;
using System;

namespace Hotel.PL.ViewModels;

public partial class CheckInPaymentViewModel : ObservableObject
{
    [ObservableProperty] private string _guestInfo = "";
    [ObservableProperty] private string _roomInfo = "";
    [ObservableProperty] private string _datesInfo = "";
    [ObservableProperty] private decimal _totalPrice;

    public event Action? OnPaymentConfirmed;
    public event Action? OnCancelled;

    public CheckInPaymentViewModel(BookingDto booking)
    {
        GuestInfo = $"Гость: {booking.GuestName}";
        RoomInfo = $"Номер: {booking.RoomNumber}";
        DatesInfo = $"Заезд: {booking.CheckInDate:dd.MM.yyyy} — Выезд: {booking.CheckOutDate:dd.MM.yyyy}";
        TotalPrice = booking.TotalPrice;
    }

    [RelayCommand]
    private void ConfirmPayment()
    {
        OnPaymentConfirmed?.Invoke();
    }

    [RelayCommand]
    private void Close()
    {
        OnCancelled?.Invoke();
    }
}
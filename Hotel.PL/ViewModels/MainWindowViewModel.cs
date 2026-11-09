using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly HotelContext _context;

    [ObservableProperty]
    private string _currentPageText = "Добро пожаловать! Выберите вкладку слева.";

    public MainWindowViewModel(HotelContext context)
    {
        _context = context;
    }

    [RelayCommand]
    private async Task ShowBookingsAsync()
    {
        try
        {
            var count = await _context.Bookings.CountAsync();
            CurrentPageText = $"Подключение к БД работает! В таблице bookings: {count} записей.";
        }
        catch (Exception ex)
        {
            CurrentPageText = $"Ошибка подключения к БД: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ShowGuests() => CurrentPageText = "Здесь будет список ГОСТЕЙ";

    [RelayCommand]
    private void ShowRooms() => CurrentPageText = "Здесь будет список НОМЕРОВ";

    [RelayCommand]
    private void ShowCleaning() => CurrentPageText = "Здесь будет список УБОРКИ";
}
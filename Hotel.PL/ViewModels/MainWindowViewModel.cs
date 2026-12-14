using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Hotel.BLL.Services;

namespace Hotel.PL.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly HotelContext _context;
    private readonly IBookingService _bookingService;

    [ObservableProperty]
    private object? _currentPage;

    [ObservableProperty]
    private string _currentPageText = "Добро пожаловать! Выберите вкладку слева.";

    public MainWindowViewModel(HotelContext context, IBookingService bookingService) 
    {
        _context = context;
        _bookingService = bookingService;
    }

    [RelayCommand]
    private void ShowRooms()
    {
        var roomsVm = new RoomsViewModel(_context);
        roomsVm.LoadRoomsCommand.Execute(null); // Загружаем данные
        CurrentPage = new Views.RoomsView { DataContext = roomsVm }; // Показываем View
    }

    [RelayCommand]
    private void ShowBookings()
    {
        var bookingsVm = new BookingsViewModel(_context, _bookingService);
        bookingsVm.LoadBookingsCommand.Execute(null);
        CurrentPage = new Views.BookingsView { DataContext = bookingsVm };
    }

    [RelayCommand]
    private void ShowGuests()
    {
        var guestsVm = new GuestsViewModel(_context);
        guestsVm.LoadGuestsCommand.Execute(null);
        CurrentPage = new Views.GuestsView { DataContext = guestsVm };
    }

    [RelayCommand]
    private void ShowCleaning()
    {
        var cleaningVm = new CleaningViewModel(_context);
        cleaningVm.LoadTasksCommand.Execute(null);
        CurrentPage = new Views.CleaningView { DataContext = cleaningVm };
    }

    private void ShowPlaceholder(string text)
    {
        CurrentPage = null; 
        CurrentPageText = text; 
    }

    [RelayCommand]
    private void ShowReports()
    {
        var reportsVm = new ReportsViewModel(_context);
        CurrentPage = new Views.ReportsView { DataContext = reportsVm };
    }

        [RelayCommand]
    private void Logout()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            var loginWindow = new Views.LoginWindow();
            loginWindow.Show();
            
            // Закрываем все текущие окна (MainWindow)
            foreach (var window in desktop.Windows.ToList())
            {
                if (window != loginWindow)
                    window.Close();
            }
            
            desktop.MainWindow = loginWindow;
        }
    }
}
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Hotel.BLL.Services;
using Hotel.Interfaces.Services;

namespace Hotel.PL.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly HotelContext _context;
    private readonly IBookingService _bookingService;
    private readonly IGuestService _guestService;
    private readonly IRoomService _roomService;
    private readonly ICleaningService _cleaningService;
    private readonly IReportService _reportService;

    [ObservableProperty]
    private object? _currentPage;

    [ObservableProperty]
    private string _currentPageText = "Добро пожаловать! Выберите вкладку слева.";

    [ObservableProperty] private string _bookingsButtonColor = "Transparent";
    [ObservableProperty] private string _guestsButtonColor = "Transparent";
    [ObservableProperty] private string _roomsButtonColor = "Transparent";
    [ObservableProperty] private string _cleaningButtonColor = "Transparent";
    [ObservableProperty] private string _reportsButtonColor = "Transparent";

    public MainWindowViewModel(
        HotelContext context,
        IBookingService bookingService,
        IGuestService guestService,
        IRoomService roomService,
        ICleaningService cleaningService,
        IReportService reportService)
    {
        _context = context;
        _bookingService = bookingService;
        _guestService = guestService;
        _roomService = roomService;
        _cleaningService = cleaningService;
        _reportService = reportService;
    }

    private void ResetButtonColors()
    {
        BookingsButtonColor = "Transparent";
        GuestsButtonColor = "Transparent";
        RoomsButtonColor = "Transparent";
        CleaningButtonColor = "Transparent";
        ReportsButtonColor = "Transparent";
    }

    [RelayCommand]
    private void ShowRooms()
    {
        try
        {
            ResetButtonColors();
            RoomsButtonColor = "#3A5169";

            var roomsVm = new RoomsViewModel(_roomService);
            roomsVm.LoadRoomsCommand.Execute(null);
            CurrentPage = new Views.RoomsView { DataContext = roomsVm };
            CurrentPageText = "Добро пожаловать! Выберите вкладку слева.";
        }
        catch (Exception ex)
        {
            CurrentPage = null;
            CurrentPageText = $"Ошибка загрузки номеров: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ShowBookings()
    {
        try
        {
            ResetButtonColors();
            BookingsButtonColor = "#3A5169";

            var bookingsVm = new BookingsViewModel(_bookingService); // <-- без _context
            bookingsVm.LoadBookingsCommand.Execute(null);
            CurrentPage = new Views.BookingsView { DataContext = bookingsVm };
            CurrentPageText = "Добро пожаловать! Выберите вкладку слева.";
        }
        catch (Exception ex)
        {
            CurrentPage = null;
            CurrentPageText = $"Ошибка загрузки броней: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ShowGuests()
    {
        try
        {
            ResetButtonColors();
            GuestsButtonColor = "#3A5169";

            var guestsVm = new GuestsViewModel(_guestService); // <-- без _context
            guestsVm.LoadGuestsCommand.Execute(null);
            CurrentPage = new Views.GuestsView { DataContext = guestsVm };
            CurrentPageText = "Добро пожаловать! Выберите вкладку слева.";
        }
        catch (Exception ex)
        {
            CurrentPage = null;
            CurrentPageText = $"Ошибка загрузки гостей: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ShowCleaning()
    {
        try
        {
            ResetButtonColors();
            CleaningButtonColor = "#3A5169";

            var cleaningVm = new CleaningViewModel(_cleaningService); // <-- без _context
            cleaningVm.LoadTasksCommand.Execute(null);
            CurrentPage = new Views.CleaningView { DataContext = cleaningVm };
            CurrentPageText = "Добро пожаловать! Выберите вкладку слева.";
        }
        catch (Exception ex)
        {
            CurrentPage = null;
            CurrentPageText = $"Ошибка загрузки уборок: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ShowReports()
    {
        try
        {
            ResetButtonColors();
            ReportsButtonColor = "#3A5169";

            var reportsVm = new ReportsViewModel(_context, _reportService); // <-- с _context (для PDF)
            CurrentPage = new Views.ReportsView { DataContext = reportsVm };
            CurrentPageText = "Добро пожаловать! Выберите вкладку слева.";
        }
        catch (Exception ex)
        {
            CurrentPage = null;
            CurrentPageText = $"Ошибка загрузки отчетов: {ex.Message}";
        }
    }

    [RelayCommand]
    private void Logout()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            var loginWindow = new Views.LoginWindow(_context);
            loginWindow.Show();

            foreach (var window in desktop.Windows.ToList())
            {
                if (window != loginWindow)
                    window.Close();
            }

            desktop.MainWindow = loginWindow;
        }
    }
}
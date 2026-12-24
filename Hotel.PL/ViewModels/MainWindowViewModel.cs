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
    private readonly IGuestService _guestService;
    private readonly IRoomService _roomService;
    private readonly ICleaningService _cleaningService;
    private readonly IReportService _reportService;

    [ObservableProperty]
    private object? _currentPage;

    [ObservableProperty]
    private string _currentPageText = "Добро пожаловать! Выберите вкладку слева.";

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

    [RelayCommand]
    private void ShowRooms()
    {
        var roomsVm = new RoomsViewModel(_context, _roomService);
        roomsVm.LoadRoomsCommand.Execute(null);
        CurrentPage = new Views.RoomsView { DataContext = roomsVm };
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
        var guestsVm = new GuestsViewModel(_context, _guestService);
        guestsVm.LoadGuestsCommand.Execute(null);
        CurrentPage = new Views.GuestsView { DataContext = guestsVm };
    }

    [RelayCommand]
    private void ShowCleaning()
    {
        var cleaningVm = new CleaningViewModel(_context, _cleaningService);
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
        var reportsVm = new ReportsViewModel(_context, _reportService);
        CurrentPage = new Views.ReportsView { DataContext = reportsVm };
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
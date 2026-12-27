using Avalonia.Controls;
using Hotel.BLL.Services;
using Hotel.DAL.Data;
using Hotel.PL.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using Hotel.Interfaces.Services;

namespace Hotel.PL.Views;

public partial class LoginWindow : Window
{
    public LoginWindow() { InitializeComponent(); }

    public LoginWindow(HotelContext context)
    {
        InitializeComponent();
        var vm = new LoginViewModel();
        DataContext = vm;

        // Проверка подключения к БД
        _ = CheckDatabaseConnectionAsync(context);

        vm.OnLoginSuccess += () =>
        {
            var bookingService = new BookingService(context);
            var guestService = new GuestService(context);
            var roomService = new RoomService(context);
            var cleaningService = new CleaningService(context);
            var reportService = new ReportService(context);
            var mainWindow = new MainWindow(context, bookingService, guestService, roomService, cleaningService, reportService);
            mainWindow.WindowState = this.WindowState;
            if (this.WindowState == WindowState.Normal)
            {
                mainWindow.Width = this.Width;
                mainWindow.Height = this.Height;
            }
            mainWindow.Show();
            this.Close();
        };
    }

    private async Task CheckDatabaseConnectionAsync(HotelContext context)
    {
        try
        {
            bool canConnect = await context.Database.CanConnectAsync();
            if (!canConnect)
            {
                await ShowMessageAsync("Не удалось подключиться к базе данных. Проверьте, запущен ли PostgreSQL.");
            }
        }
        catch (Exception ex)
        {
            await ShowMessageAsync($"Ошибка подключения к БД: {ex.Message}");
        }
    }

    private async Task ShowMessageAsync(string message)
    {
        var window = new Window
        {
            Title = "Предупреждение",
            Width = 500,
            Height = 200,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new TextBlock
            {
                Text = message,
                Margin = new Avalonia.Thickness(20),
                TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                FontSize = 16
            }
        };
        await window.ShowDialog(this);
    }
}
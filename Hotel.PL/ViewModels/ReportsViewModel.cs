using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Hotel.DomainModel.Enums;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using System;
using System.Linq;
using System.Threading.Tasks;
using Hotel.PL.Services;
using System.IO;
using Avalonia.Controls;

namespace Hotel.PL.ViewModels;

public partial class ReportsViewModel : ObservableObject
{
    private readonly HotelContext _context;

    [ObservableProperty] private DateTimeOffset? _dateFrom = new DateTimeOffset(new DateTime(2026, 1, 1));
    [ObservableProperty] private DateTimeOffset? _dateTo = new DateTimeOffset(new DateTime(2026, 12, 31));

    [ObservableProperty] private ISeries[] _revenueSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _revenueXAxes = Array.Empty<Axis>();

    [ObservableProperty] private ISeries[] _servicesSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _servicesXAxes = Array.Empty<Axis>();

    [ObservableProperty] private ISeries[] _roomTypesSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _roomTypesXAxes = Array.Empty<Axis>();

    public ReportsViewModel(HotelContext context)
    {
        _context = context;
        _ = LoadAllChartsAsync();
    }

    partial void OnDateFromChanged(DateTimeOffset? value) => _ = LoadAllChartsAsync();
    partial void OnDateToChanged(DateTimeOffset? value) => _ = LoadAllChartsAsync();

    [RelayCommand]
    public async Task LoadAllChartsAsync()
    {
        if (DateFrom == null || DateTo == null) return;

        var from = DateTime.SpecifyKind(DateFrom.Value.DateTime.Date, DateTimeKind.Utc);
        var to = DateTime.SpecifyKind(DateTo.Value.DateTime.Date, DateTimeKind.Utc);

        await LoadRevenueChartAsync(from, to);
        await LoadServicesChartAsync(from, to);
        await LoadRoomTypesChartAsync(from, to);
    }

    private async Task LoadRevenueChartAsync(DateTime from, DateTime to)
    {
        var rawData = await _context.Bookings
            .Where(b => b.Status != BookingStatus.Cancelled && b.CheckInDate >= from && b.CheckInDate <= to)
            .GroupBy(b => new { b.CheckInDate.Year, b.CheckInDate.Month })
            .Select(g => new { 
                Year = g.Key.Year,
                Month = g.Key.Month, 
                Total = g.Sum(b => b.TotalPrice) 
            })
            .ToListAsync();

        var data = rawData
            .Select(d => new { 
                Label = $"{d.Month:D2}.{d.Year}", 
                Total = d.Total 
            })
            .OrderBy(d => d.Label)
            .ToList();

        RevenueSeries = new ISeries[]
        {
            new ColumnSeries<double>
            {
                Values = data.Select(d => (double)d.Total).ToArray(),
                Fill = new SolidColorPaint(SKColors.SeaGreen),
                Name = "Выручка (руб.)"
            }
        };

        RevenueXAxes = new[]
        {
            new Axis 
            { 
                Labels = data.Select(d => d.Label).ToArray(), 
                TextSize = 12,
                LabelsPaint = new SolidColorPaint(SKColors.Black),
                MinStep = 1
            }
        };
    }

    private async Task LoadServicesChartAsync(DateTime from, DateTime to)
    {
        var rawData = await _context.BookingServices
            .Include(bs => bs.Service)
            .Include(bs => bs.Booking)
            .Where(bs => bs.Booking!.CheckInDate >= from && bs.Booking.CheckInDate <= to)
            .GroupBy(bs => bs.Service!.Name)
            .Select(g => new { Name = g.Key, Count = g.Sum(bs => bs.Quantity) })
            .ToListAsync();

        var data = rawData.OrderByDescending(x => x.Count).ToList();

        ServicesSeries = new ISeries[]
        {
            new ColumnSeries<double>
            {
                Values = data.Select(d => (double)d.Count).ToArray(),
                Fill = new SolidColorPaint(SKColors.CornflowerBlue),
                Name = "Количество заказов"
            }
        };

        ServicesXAxes = new[]
        {
            new Axis 
            { 
                Labels = data.Select(d => d.Name).ToArray(), 
                TextSize = 12,
                LabelsPaint = new SolidColorPaint(SKColors.Black),
                MinStep = 1,
            }
        };
    }

    private async Task LoadRoomTypesChartAsync(DateTime from, DateTime to)
    {
        var roomTypes = await _context.RoomTypes.ToDictionaryAsync(rt => rt.TypeId, rt => rt.Name);

        var bookings = await _context.Bookings
            .Where(b => b.Status != BookingStatus.Cancelled && b.CheckInDate >= from && b.CheckInDate <= to)
            .ToListAsync();

        var data = bookings
            .GroupBy(b => b.RoomTypeId.HasValue && roomTypes.ContainsKey(b.RoomTypeId.Value) 
                ? roomTypes[b.RoomTypeId.Value] 
                : "Не указан")
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .ToList();

        RoomTypesSeries = new ISeries[]
        {
            new ColumnSeries<double>
            {
                Values = data.Select(d => (double)d.Count).ToArray(),
                Fill = new SolidColorPaint(SKColors.OrangeRed),
                Name = "Количество броней"
            }
        };

        RoomTypesXAxes = new[]
        {
            new Axis 
            { 
                Labels = data.Select(d => d.Name).ToArray(), 
                TextSize = 12,
                LabelsPaint = new SolidColorPaint(SKColors.Black),
                MinStep = 1,
            }
        };
    }

    private readonly PdfReportService _pdfService = new();

    [RelayCommand]
    private async Task ExportToPdf()
    {
        try
        {
            if (DateFrom == null || DateTo == null) return;

            var from = DateTime.SpecifyKind(DateFrom.Value.DateTime.Date, DateTimeKind.Utc);
            var to = DateTime.SpecifyKind(DateTo.Value.DateTime.Date, DateTimeKind.Utc);

            var bookings = await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .Where(b => b.CheckInDate >= from && b.CheckInDate <= to)
                .ToListAsync();

            var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            var filePath = Path.Combine(desktopPath, $"Отчет_БАРС_{DateTime.Now:dd_MM_yyyy_HH_mm}.pdf");

            _pdfService.GenerateBookingsReport(bookings, filePath, DateFrom.Value.DateTime, DateTo.Value.DateTime);

            await ShowMessageWindowAsync($"Отчёт успешно создан!\n\nПуть: {filePath}");
        }
        catch (Exception ex)
        {
            await ShowMessageWindowAsync($"Ошибка при создании PDF: {ex.Message}");
        }
    }

    private async Task ShowMessageWindowAsync(string message)
    {
        var mainWindow = Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.Windows.FirstOrDefault(w => w.IsActive) ?? desktop.MainWindow
            : null;

        if (mainWindow != null)
        {
            var window = new Window
            {
                Title = "Сообщение",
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
            await window.ShowDialog(mainWindow);
        }
    }
}
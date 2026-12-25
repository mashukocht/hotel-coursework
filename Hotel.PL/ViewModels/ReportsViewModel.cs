using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.BLL.Services;
using Hotel.DAL.Data;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class ReportsViewModel : ObservableObject
{
    private readonly HotelContext _context;
    private readonly IReportService _reportService;
    private readonly PdfReportService _pdfService = new();

    [ObservableProperty] private DateTimeOffset? _dateFrom = new DateTimeOffset(new DateTime(2026, 1, 1));
    [ObservableProperty] private DateTimeOffset? _dateTo = new DateTimeOffset(new DateTime(2026, 12, 31));

    [ObservableProperty] private ISeries[] _revenueSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _revenueXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _revenueYAxes = Array.Empty<Axis>();

    [ObservableProperty] private ISeries[] _servicesSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _servicesXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _servicesYAxes = Array.Empty<Axis>();

    [ObservableProperty] private ISeries[] _roomTypesSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _roomTypesXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _roomTypesYAxes = Array.Empty<Axis>();

    public ReportsViewModel(HotelContext context, IReportService reportService)
    {
        _context = context;
        _reportService = reportService;
        _ = LoadAllChartsAsync();
    }

    partial void OnDateFromChanged(DateTimeOffset? value) => _ = LoadAllChartsAsync();
    partial void OnDateToChanged(DateTimeOffset? value) => _ = LoadAllChartsAsync();

    [RelayCommand]
    public async Task LoadAllChartsAsync()
    {
        try
        {
            if (DateFrom == null || DateTo == null) return;

            var from = DateTime.SpecifyKind(DateFrom.Value.DateTime.Date, DateTimeKind.Utc);
            var to = DateTime.SpecifyKind(DateTo.Value.DateTime.Date, DateTimeKind.Utc);

            await LoadRevenueChartAsync(from, to);
            await LoadServicesChartAsync(from, to);
            await LoadRoomTypesChartAsync(from, to);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Ошибка загрузки отчетов: {ex.Message}");
        }
    }

    private async Task LoadRevenueChartAsync(DateTime from, DateTime to)
    {
        var data = await _reportService.GetRevenueAsync(from, to);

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
                MinStep = 1,
                ForceStepToMin = true,
                LabelsRotation = -15
            }
        };

        RevenueYAxes = new[]
        {
            new Axis
            {
                TextSize = 12,
                LabelsPaint = new SolidColorPaint(SKColors.Black),
                MinLimit = 0
            }
        };
    }

    private async Task LoadServicesChartAsync(DateTime from, DateTime to)
    {
        var data = await _reportService.GetServicesStatsAsync(from, to);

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
                ForceStepToMin = true,
                LabelsRotation = -15
            }
        };

        ServicesYAxes = new[]
        {
            new Axis
            {
                TextSize = 12,
                LabelsPaint = new SolidColorPaint(SKColors.Black),
                MinLimit = 0
            }
        };
    }

    private async Task LoadRoomTypesChartAsync(DateTime from, DateTime to)
    {
        var data = await _reportService.GetRoomTypesStatsAsync(from, to);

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
                ForceStepToMin = true,
                LabelsRotation = -15
            }
        };

        RoomTypesYAxes = new[]
        {
            new Axis
            {
                TextSize = 12,
                LabelsPaint = new SolidColorPaint(SKColors.Black),
                MinLimit = 0
            }
        };
    }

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
            var window = new Avalonia.Controls.Window
            {
                Title = "Сообщение",
                Width = 500,
                Height = 200,
                WindowStartupLocation = Avalonia.Controls.WindowStartupLocation.CenterOwner,
                Content = new Avalonia.Controls.TextBlock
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
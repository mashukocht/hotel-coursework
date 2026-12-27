using Avalonia;
using Hotel.BLL.Services;
using Hotel.DAL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using Hotel.Interfaces.Services;

namespace Hotel.PL;

class Program
{
    private const string ConnectionString = "Host=localhost;Port=5432;Database=Hotel_DB;Username=postgres;Password=postgres";

    private static HotelContext? _context;

    public static HotelContext GetHotelContext()
    {
        if (_context == null)
        {
            var optionsBuilder = new DbContextOptionsBuilder<HotelContext>();
            optionsBuilder.UseNpgsql(ConnectionString, o =>
            {
                o.MapEnum<Hotel.DomainModel.Enums.CleanStatus>("clean_status");
                o.MapEnum<Hotel.DomainModel.Enums.RoomStatus>("occupancy_status");
                o.MapEnum<Hotel.DomainModel.Enums.BookingStatus>("booking_status");
                o.MapEnum<Hotel.DomainModel.Enums.CleaningTaskType>("cleaning_type");
                o.MapEnum<Hotel.DomainModel.Enums.CleaningTaskStatus>("cleaning_status");
            });
            _context = new HotelContext(optionsBuilder.Options);
        }
        return _context;
    }

    [STAThread]
    public static void Main(string[] args)
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

        // Глобальный обработчик исключений (для ошибок вне UI-потока)
        AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
        {
            var ex = e.ExceptionObject as Exception;
            ShowErrorWindow($"Критическая ошибка: {ex?.Message}");
        };

        var services = new ServiceCollection();

        services.AddDbContext<HotelContext>(options =>
            options.UseNpgsql(ConnectionString, o =>
            {
                o.MapEnum<Hotel.DomainModel.Enums.CleanStatus>("clean_status");
                o.MapEnum<Hotel.DomainModel.Enums.RoomStatus>("occupancy_status");
                o.MapEnum<Hotel.DomainModel.Enums.BookingStatus>("booking_status");
                o.MapEnum<Hotel.DomainModel.Enums.CleaningTaskType>("cleaning_type");
                o.MapEnum<Hotel.DomainModel.Enums.CleaningTaskStatus>("cleaning_status");
            }));

        services.AddTransient<IBookingService, BookingService>();
        services.AddTransient<IGuestService, GuestService>();
        services.AddTransient<IRoomService, RoomService>();
        services.AddTransient<IReportService, ReportService>();
        services.AddTransient<ICleaningService, CleaningService>();

        services.AddTransient<MainWindow>();

        var serviceProvider = services.BuildServiceProvider();

        BuildAvaloniaApp(serviceProvider).StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp(IServiceProvider serviceProvider)
        => AppBuilder.Configure(() => new App(serviceProvider))
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();

    // Вспомогательный метод для показа окна с ошибкой (до запуска Avalonia)
    private static void ShowErrorWindow(string message)
    {
        try
        {
            var window = new Avalonia.Controls.Window
            {
                Title = "Ошибка",
                Width = 500,
                Height = 200,
                Content = new Avalonia.Controls.TextBlock
                {
                    Text = message,
                    Margin = new Avalonia.Thickness(20),
                    TextWrapping = Avalonia.Media.TextWrapping.Wrap
                }
            };
            window.Show();
        }
        catch
        {
            // Если даже окно не показать — выводим в консоль
            Console.WriteLine(message);
        }
    }
}
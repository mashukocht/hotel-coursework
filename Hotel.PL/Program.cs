using Avalonia;
using Hotel.DAL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Hotel.PL;

class Program
{
    private const string ConnectionString = "Host=localhost;Port=5432;Database=Hotel_DB;Username=postgres";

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
            });
            _context = new HotelContext(optionsBuilder.Options);
        }
        return _context;
    }

    [STAThread]
    public static void Main(string[] args)
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        
        var services = new ServiceCollection();
        
        services.AddDbContext<HotelContext>(options =>
            options.UseNpgsql(ConnectionString, o =>
            {
                o.MapEnum<Hotel.DomainModel.Enums.CleanStatus>("clean_status");
                o.MapEnum<Hotel.DomainModel.Enums.RoomStatus>("occupancy_status");
                o.MapEnum<Hotel.DomainModel.Enums.BookingStatus>("booking_status");
            }));

        services.AddTransient<MainWindow>();

        var serviceProvider = services.BuildServiceProvider();

        BuildAvaloniaApp(serviceProvider).StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp(IServiceProvider serviceProvider)
        => AppBuilder.Configure(() => new App(serviceProvider))
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
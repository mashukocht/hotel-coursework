using Avalonia;
using Hotel.DAL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Hotel.PL;

class Program
{
    private const string ConnectionString = 
        "Host=localhost;Port=5432;Database=Hotel_DB;Username=postgres";

    [STAThread]
    public static void Main(string[] args)
    {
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
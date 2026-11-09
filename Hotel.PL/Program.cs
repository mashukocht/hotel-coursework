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
        // DI-контейнер
        var services = new ServiceCollection();
        
        // Регистрируем HotelContext с настройками подключения
        services.AddDbContext<HotelContext>(options =>
            options.UseNpgsql(ConnectionString));

        // главное окно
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
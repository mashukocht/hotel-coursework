using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Hotel.DAL.Data;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Hotel.PL;

public partial class App : Application
{
    private readonly IServiceProvider? _serviceProvider;

    public App() { }

    public App(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Берем контекст из DI или создаем вручную
            var context = _serviceProvider?.GetRequiredService<HotelContext>() 
                          ?? Program.GetHotelContext();

            // Передаем контекст в LoginWindow
            desktop.MainWindow = new Views.LoginWindow(context);
        }

        base.OnFrameworkInitializationCompleted();
    }
}
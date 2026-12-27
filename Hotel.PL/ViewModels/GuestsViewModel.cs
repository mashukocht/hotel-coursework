using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.BLL.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Hotel.Interfaces.Services;

namespace Hotel.PL.ViewModels;

public partial class GuestsViewModel : ObservableObject
{
    private readonly IGuestService _guestService;

    public ObservableCollection<GuestDto> Guests { get; } = new();

    [ObservableProperty] private string _searchText = "";
    [ObservableProperty] private int _selectedFilterIndex = 0;

    public GuestsViewModel(IGuestService guestService)
    {
        _guestService = guestService;
    }

    partial void OnSearchTextChanged(string value) => _ = LoadGuestsAsync();
    partial void OnSelectedFilterIndexChanged(int value) => _ = LoadGuestsAsync();

    [RelayCommand]
    public async Task LoadGuestsAsync()
    {
        try
        {
            Guests.Clear();
            var list = await _guestService.GetAllGuestsAsync(SearchText, SelectedFilterIndex);
            foreach (var g in list) Guests.Add(g);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Ошибка загрузки гостей: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task CreateGuestAsync()
    {
        var mainWindow = Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.Windows.FirstOrDefault(w => w.IsActive) ?? desktop.MainWindow
            : null;

        if (mainWindow != null)
        {
            var window = new Views.GuestEditWindow(_guestService, null);
            await window.ShowDialog(mainWindow);
            await LoadGuestsAsync();
        }
    }

    [RelayCommand]
    private async Task EditGuestAsync(GuestDto? guestDto)
    {
        if (guestDto == null) return;

        var mainWindow = Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.Windows.FirstOrDefault(w => w.IsActive) ?? desktop.MainWindow
            : null;

        if (mainWindow != null)
        {
            var window = new Views.GuestEditWindow(_guestService, guestDto);
            await window.ShowDialog(mainWindow);
            await LoadGuestsAsync();
        }
    }
}
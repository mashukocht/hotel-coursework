using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Hotel.DomainModel.Enums;
using Hotel.Interfaces.DTO;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class GuestsViewModel : ObservableObject
{
    private readonly HotelContext _context;

    public ObservableCollection<GuestDto> Guests { get; } = new();

    [ObservableProperty] private string _searchText = "";
    [ObservableProperty] private int _selectedFilterIndex = 0;

    public GuestsViewModel(HotelContext context)
    {
        _context = context;
    }

    partial void OnSearchTextChanged(string value) => _ = LoadGuestsAsync();
    partial void OnSelectedFilterIndexChanged(int value) => _ = LoadGuestsAsync();

    [RelayCommand]
    public async Task LoadGuestsAsync()
    {
        Guests.Clear();
        var query = _context.Guests
            .Include(g => g.Bookings)
            .ThenInclude(b => b.Room)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            query = query.Where(g => g.FullName.ToLower().Contains(search) || 
                                     (g.Phone != null && g.Phone.Contains(search)));
        }

        switch (SelectedFilterIndex)
        {
            case 1: // Сейчас в гостинице
                query = query.Where(g => g.Bookings.Any(b => b.Status == BookingStatus.CheckedIn));
                break;
            case 2: // С бронями на будущее
                query = query.Where(g => g.Bookings.Any(b => b.Status == BookingStatus.Booked));
                break;
            case 3: // Выехали
                query = query.Where(g => g.Bookings.Any(b => b.Status == BookingStatus.CheckedOut));
                break;
        }

        var guestsFromDb = await query.ToListAsync();
        
        foreach (var guest in guestsFromDb)
        {
            // Ищем активную бронь (заселен), чтобы показать номер комнаты
            var activeBooking = guest.Bookings.FirstOrDefault(b => b.Status == BookingStatus.CheckedIn);
            string roomNumber = activeBooking?.Room?.RoomNumber ?? "";

            Guests.Add(new GuestDto
            {
                GuestId = guest.GuestId,
                FullName = guest.FullName,
                Phone = guest.Phone,
                Email = guest.Email,
                BirthDate = guest.BirthDate,
                RoomNumber = roomNumber
            });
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
            var window = new Views.GuestEditWindow(_context, null); // null = новый гость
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
            var window = new Views.GuestEditWindow(_context, guestDto); // Передаем гостя для редактирования
            await window.ShowDialog(mainWindow);
            await LoadGuestsAsync();
        }
    }
}
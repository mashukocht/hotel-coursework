using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class GuestsViewModel : ObservableObject
{
    private readonly HotelContext _context;

    public ObservableCollection<Guest> Guests { get; } = new();

    [ObservableProperty]
    private string _searchText = "";

    public GuestsViewModel(HotelContext context)
    {
        _context = context;
    }

    [RelayCommand]
    public async Task LoadGuestsAsync()
    {
        Guests.Clear();
        var query = _context.Guests.AsQueryable();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.ToLower();
            query = query.Where(g => g.FullName.ToLower().Contains(search) || (g.Phone != null && g.Phone.Contains(search)));
        }

        var guestsFromDb = await query.ToListAsync();
        foreach (var guest in guestsFromDb)
        {
            Guests.Add(guest);
        }
    }

    partial void OnSearchTextChanged(string value)
    {
        _ = LoadGuestsAsync();
    }
}
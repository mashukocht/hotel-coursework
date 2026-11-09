using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class RoomsViewModel : ObservableObject
{
    private readonly HotelContext _context;

    public ObservableCollection<Room> Rooms { get; } = new();

    public RoomsViewModel(HotelContext context)
    {
        _context = context;
    }

    [RelayCommand]
    public async Task LoadRoomsAsync()
    {
        Rooms.Clear();
        
        var roomsFromDb = await _context.Rooms
            .Include(r => r.RoomType)
            .ToListAsync();

        foreach (var room in roomsFromDb)
        {
            Rooms.Add(room);
        }
    }
}
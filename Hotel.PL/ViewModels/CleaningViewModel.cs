using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using Hotel.DomainModel.Enums;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class CleaningViewModel : ObservableObject
{
    private readonly HotelContext _context;

    // Список грязных номеров
    public ObservableCollection<Room> DirtyRooms { get; } = new();

    public CleaningViewModel(HotelContext context)
    {
        _context = context;
    }

    [RelayCommand]
    public async Task LoadDirtyRoomsAsync()
    {
        DirtyRooms.Clear();
        
        // Достаем только те номера, которые грязные
        var rooms = await _context.Rooms
            .Include(r => r.RoomType)
            .Where(r => r.CleanStatus == CleanStatus.Dirty)
            .ToListAsync();

        foreach (var room in rooms)
        {
            DirtyRooms.Add(room);
        }
    }

    [RelayCommand]
    private async Task CleanRoomAsync(Room? room)
    {
        if (room == null) return;

        // Меняем статус на "Чисто"
        room.CleanStatus = CleanStatus.Clean;
        room.LastCleanDate = System.DateTime.UtcNow; // Обновляем дату уборки
        
        await _context.SaveChangesAsync();
        await LoadDirtyRoomsAsync(); // Обновляем список
    }
}
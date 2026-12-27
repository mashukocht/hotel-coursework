using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.BLL.Services;
using Hotel.Interfaces.Services;
using Hotel.Interfaces.DTO;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class RoomsViewModel : ObservableObject
{
    private readonly IRoomService _roomService;

    public ObservableCollection<RoomTypeDto> RoomTypes { get; } = new();

    public RoomsViewModel(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [RelayCommand]
    public async Task LoadRoomsAsync()
    {
        try
        {
            RoomTypes.Clear();
            var types = await _roomService.GetAllRoomTypesAsync();
            foreach (var t in types) RoomTypes.Add(t);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Ошибка загрузки номеров: {ex.Message}");
        }
    }
}
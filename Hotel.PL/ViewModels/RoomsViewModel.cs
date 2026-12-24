using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Hotel.BLL.Services;
using Hotel.DAL.Data;
using Hotel.Interfaces.DTO;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel.PL.ViewModels;

public partial class RoomsViewModel : ObservableObject
{
    private readonly HotelContext _context;
    private readonly IRoomService _roomService;

    public ObservableCollection<RoomDto> Rooms { get; } = new();

    public RoomsViewModel(HotelContext context, IRoomService roomService)
    {
        _context = context;
        _roomService = roomService;
    }

    [RelayCommand]
    public async Task LoadRoomsAsync()
    {
        Rooms.Clear();
        var list = await _roomService.GetAllRoomsAsync();
        foreach (var r in list) Rooms.Add(r);
    }
}
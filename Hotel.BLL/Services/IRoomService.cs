using Hotel.Interfaces.DTO;

namespace Hotel.BLL.Services;

public interface IRoomService
{
    Task<List<RoomDto>> GetAllRoomsAsync();
    Task<List<RoomTypeDto>> GetAllRoomTypesAsync();
    Task AddRoomAsync(RoomDto roomDto);
    Task UpdateRoomAsync(RoomDto roomDto);
    Task DeleteRoomAsync(int roomId);
}
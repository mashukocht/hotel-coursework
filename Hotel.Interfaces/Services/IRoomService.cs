using Hotel.Interfaces.DTO;

namespace Hotel.Interfaces.Services;


public interface IRoomService
{
    Task<List<RoomTypeDto>> GetAllRoomTypesAsync();
}
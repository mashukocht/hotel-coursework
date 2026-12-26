using Hotel.Interfaces.DTO;

namespace Hotel.BLL.Services;

public interface IRoomService
{
    Task<List<RoomTypeDto>> GetAllRoomTypesAsync();
}
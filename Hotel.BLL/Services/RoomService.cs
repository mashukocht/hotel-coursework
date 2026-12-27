using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using Hotel.DomainModel.Enums;
using Hotel.Interfaces.DTO;
using Microsoft.EntityFrameworkCore;
using Hotel.Interfaces.Services;

namespace Hotel.BLL.Services;

public class RoomService : IRoomService
{
    private readonly HotelContext _context;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public RoomService(HotelContext context)
    {
        _context = context;
    }

    public async Task<List<RoomTypeDto>> GetAllRoomTypesAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            var types = await _context.RoomTypes.ToListAsync();
            var result = new List<RoomTypeDto>();

            foreach (var t in types)
            {
                int totalRooms = await _context.Rooms.CountAsync(r => r.TypeId == t.TypeId);
                int availableRooms = await _context.Rooms.CountAsync(r =>
                    r.TypeId == t.TypeId &&
                    r.OccupancyStatus == RoomStatus.Free &&
                    r.CleanStatus == CleanStatus.Clean);

                result.Add(new RoomTypeDto
                {
                    RoomTypeId = t.TypeId,
                    Name = t.Name,
                    Description = t.Description,
                    BasePrice = t.PricePerNight,
                    Capacity = t.Capacity,
                    PhotoPath = GetPhotoPath(t.Name),
                    TotalRooms = totalRooms,
                    AvailableRooms = availableRooms
                });
            }

            return result;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private static string GetPhotoPath(string typeName) => typeName switch
    {
        "Стандарт" => "avares://Hotel.PL/Assets/Rooms/standart.jpg",
        "Стандарт Твин" => "avares://Hotel.PL/Assets/Rooms/standart_twin.jpg",
        "Комфорт" => "avares://Hotel.PL/Assets/Rooms/comfort.jpg",
        "Семейный" => "avares://Hotel.PL/Assets/Rooms/family.jpg",
        "Апартаменты" => "avares://Hotel.PL/Assets/Rooms/apartments.jpg",
        "Люкс" => "avares://Hotel.PL/Assets/Rooms/lux.jpg",
        _ => "avares://Hotel.PL/Assets/Rooms/standart.jpg"
    };
}
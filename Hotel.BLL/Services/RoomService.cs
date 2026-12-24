using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using Hotel.DomainModel.Enums;
using Hotel.Interfaces.DTO;
using Microsoft.EntityFrameworkCore;

namespace Hotel.BLL.Services;

public class RoomService : IRoomService
{
    private readonly HotelContext _context;

    public RoomService(HotelContext context)
    {
        _context = context;
    }

    public async Task<List<RoomDto>> GetAllRoomsAsync()
    {
        var rooms = await _context.Rooms
            .Include(r => r.RoomType)
            .ToListAsync();

        return rooms.Select(r => new RoomDto
        {
            RoomId = r.RoomId,
            RoomNumber = r.RoomNumber,
            Floor = r.Floor,
            RoomTypeId = r.TypeId,
            RoomTypeName = r.RoomType?.Name ?? "",
            Status = TranslateOccupancyStatus(r.OccupancyStatus),
            CleanStatus = TranslateCleanStatus(r.CleanStatus),
            Notes = r.Notes
        }).ToList();
    }

    public async Task<List<RoomTypeDto>> GetAllRoomTypesAsync()
    {
        var types = await _context.RoomTypes.ToListAsync();
        return types.Select(t => new RoomTypeDto
        {
            RoomTypeId = t.TypeId,
            Name = t.Name,
            Description = t.Description,
            BasePrice = t.PricePerNight,
            Capacity = t.Capacity
        }).ToList();
    }

    public async Task AddRoomAsync(RoomDto roomDto)
    {
        var room = new Room
        {
            RoomNumber = roomDto.RoomNumber,
            Floor = roomDto.Floor,
            TypeId = roomDto.RoomTypeId,
            OccupancyStatus = TranslateOccupancyStatusReverse(roomDto.Status),
            CleanStatus = TranslateCleanStatusReverse(roomDto.CleanStatus),
            Notes = roomDto.Notes
        };
        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateRoomAsync(RoomDto roomDto)
    {
        var room = await _context.Rooms.FindAsync(roomDto.RoomId);
        if (room == null) return;

        room.RoomNumber = roomDto.RoomNumber;
        room.Floor = roomDto.Floor;
        room.TypeId = roomDto.RoomTypeId;
        room.OccupancyStatus = TranslateOccupancyStatusReverse(roomDto.Status);
        room.CleanStatus = TranslateCleanStatusReverse(roomDto.CleanStatus);
        room.Notes = roomDto.Notes;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteRoomAsync(int roomId)
    {
        var room = await _context.Rooms.FindAsync(roomId);
        if (room != null)
        {
            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
        }
    }

    private static string TranslateOccupancyStatus(RoomStatus status) => status switch
    {
        RoomStatus.Free => "Свободен",
        RoomStatus.Occupied => "Занят",
        RoomStatus.Repair => "Ремонт",
        _ => status.ToString()
    };

    private static RoomStatus TranslateOccupancyStatusReverse(string status) => status switch
    {
        "Свободен" => RoomStatus.Free,
        "Занят" => RoomStatus.Occupied,
        "Ремонт" => RoomStatus.Repair,
        _ => RoomStatus.Free
    };

    private static string TranslateCleanStatus(CleanStatus status) => status switch
    {
        CleanStatus.Clean => "Чисто",
        CleanStatus.Dirty => "Грязно",
        _ => status.ToString()
    };

    private static CleanStatus TranslateCleanStatusReverse(string status) => status switch
    {
        "Чисто" => CleanStatus.Clean,
        "Грязно" => CleanStatus.Dirty,
        _ => CleanStatus.Clean
    };
}
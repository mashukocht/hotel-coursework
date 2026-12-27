using Hotel.DAL.Data;
using Hotel.DomainModel.Enums;
using Microsoft.EntityFrameworkCore;
using Hotel.Interfaces.Services;

namespace Hotel.BLL.Services;

public class ReportService : IReportService
{
    private readonly HotelContext _context;

    public ReportService(HotelContext context)
    {
        _context = context;
    }

    public async Task<List<(string Label, decimal Total)>> GetRevenueAsync(DateTime from, DateTime to)
    {
        var rawData = await _context.Bookings
            .Where(b => b.Status != BookingStatus.Cancelled && b.CheckInDate >= from && b.CheckInDate <= to)
            .GroupBy(b => new { b.CheckInDate.Year, b.CheckInDate.Month })
            .Select(g => new
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                Total = g.Sum(b => b.TotalPrice)
            })
            .ToListAsync();

        return rawData
            .Select(d => ($"{d.Month:D2}.{d.Year}", d.Total))
            .OrderBy(x => x.Item1)
            .ToList();
    }

    public async Task<List<(string Name, int Count)>> GetServicesStatsAsync(DateTime from, DateTime to)
    {
        var rawData = await _context.BookingServices
            .Include(bs => bs.Service)
            .Include(bs => bs.Booking)
            .Where(bs => bs.Booking!.CheckInDate >= from && bs.Booking.CheckInDate <= to)
            .GroupBy(bs => bs.Service!.Name)
            .Select(g => new { Name = g.Key, Count = g.Sum(bs => bs.Quantity) })
            .ToListAsync();

        return rawData
            .OrderByDescending(x => x.Count)
            .Select(x => (x.Name, x.Count))
            .ToList();
    }

    public async Task<List<(string Name, int Count)>> GetRoomTypesStatsAsync(DateTime from, DateTime to)
    {
        var roomTypes = await _context.RoomTypes.ToDictionaryAsync(rt => rt.TypeId, rt => rt.Name);

        var bookings = await _context.Bookings
            .Where(b => b.Status != BookingStatus.Cancelled && b.CheckInDate >= from && b.CheckInDate <= to)
            .ToListAsync();

        return bookings
            .GroupBy(b => b.RoomTypeId.HasValue && roomTypes.ContainsKey(b.RoomTypeId.Value)
                ? roomTypes[b.RoomTypeId.Value]
                : "Не указан")
            .Select(g => (g.Key, g.Count()))
            .OrderByDescending(x => x.Item2)
            .ToList();
    }
}
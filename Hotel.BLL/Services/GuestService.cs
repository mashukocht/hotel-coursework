using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using Hotel.DomainModel.Enums;
using Hotel.Interfaces.DTO;
using Microsoft.EntityFrameworkCore;

namespace Hotel.BLL.Services;

public class GuestService : IGuestService
{
    private readonly HotelContext _context;

    public GuestService(HotelContext context)
    {
        _context = context;
    }

    public async Task<List<GuestDto>> GetAllGuestsAsync(string searchText, int filterIndex)
    {
        var query = _context.Guests
            .Include(g => g.Bookings)
            .ThenInclude(b => b.Room)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var search = searchText.ToLower();
            query = query.Where(g => g.FullName.ToLower().Contains(search) ||
                                     (g.Phone != null && g.Phone.Contains(search)));
        }

        switch (filterIndex)
        {
            case 1: // Сейчас в гостинице
                query = query.Where(g => g.Bookings.Any(b => b.Status == BookingStatus.CheckedIn));
                break;
            case 2: // С бронями на будущее
                query = query.Where(g => g.Bookings.Any(b => b.Status == BookingStatus.Booked));
                break;
            case 3: // Выехали
                query = query.Where(g => g.Bookings.Any(b => b.Status == BookingStatus.CheckedOut));
                break;
        }

        var guests = await query.ToListAsync();

        return guests.Select(g => new GuestDto
        {
            GuestId = g.GuestId,
            FullName = g.FullName,
            Phone = g.Phone,
            Email = g.Email,
            BirthDate = g.BirthDate,
            RoomNumber = g.Bookings.FirstOrDefault(b => b.Status == BookingStatus.CheckedIn)?.Room?.RoomNumber ?? ""
        }).ToList();
    }

    public async Task<GuestDto?> GetGuestByIdAsync(int id)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null) return null;

        return new GuestDto
        {
            GuestId = guest.GuestId,
            FullName = guest.FullName,
            Phone = guest.Phone,
            Email = guest.Email,
            BirthDate = guest.BirthDate
        };
    }

    public async Task CreateGuestAsync(GuestDto guestDto)
    {
        var guest = new Guest
        {
            FullName = guestDto.FullName,
            Phone = guestDto.Phone,
            Email = guestDto.Email,
            BirthDate = guestDto.BirthDate
        };
        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateGuestAsync(GuestDto guestDto)
    {
        var guest = await _context.Guests.FindAsync(guestDto.GuestId);
        if (guest == null) return;

        guest.FullName = guestDto.FullName;
        guest.Phone = guestDto.Phone;
        guest.Email = guestDto.Email;
        guest.BirthDate = guestDto.BirthDate;

        await _context.SaveChangesAsync();
    }
}
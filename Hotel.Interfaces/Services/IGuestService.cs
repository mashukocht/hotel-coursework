using Hotel.Interfaces.DTO;

namespace Hotel.Interfaces.Services;

public interface IGuestService
{
    Task<List<GuestDto>> GetAllGuestsAsync(string searchText, int filterIndex);
    Task CreateGuestAsync(GuestDto guestDto);
    Task UpdateGuestAsync(GuestDto guestDto);
}
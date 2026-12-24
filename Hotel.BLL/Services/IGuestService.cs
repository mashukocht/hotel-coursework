using Hotel.Interfaces.DTO;

namespace Hotel.BLL.Services;

public interface IGuestService
{
    Task<List<GuestDto>> GetAllGuestsAsync(string searchText, int filterIndex);
    Task<GuestDto?> GetGuestByIdAsync(int id);
    Task CreateGuestAsync(GuestDto guestDto);
    Task UpdateGuestAsync(GuestDto guestDto);
}
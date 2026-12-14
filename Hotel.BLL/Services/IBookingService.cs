using Hotel.Interfaces.DTO;

namespace Hotel.BLL.Services;

public interface IBookingService
{
    Task<List<BookingDto>> GetAllBookingsAsync();
    Task CreateBookingAsync(int guestId, int roomTypeId, DateTime checkIn, DateTime checkOut, decimal totalPrice, List<int> selectedServiceIds);
    Task CheckInAsync(int bookingId);
    Task CheckOutAsync(int bookingId);
    Task CancelBookingAsync(int bookingId);
}
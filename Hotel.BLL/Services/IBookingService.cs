using Hotel.DomainModel.Entities;
using Hotel.Interfaces.DTO;

namespace Hotel.BLL.Services;

public interface IBookingService
{
    Task<List<BookingDto>> GetAllBookingsAsync();
    Task CreateBookingAsync(int guestId, int roomTypeId, DateTime checkIn, DateTime checkOut, decimal totalPrice, List<int> selectedServiceIds);
    Task CheckInAsync(int bookingId);
    Task CheckOutAsync(int bookingId);
    Task CancelBookingAsync(int bookingId);
    
    Task<List<RoomTypeDto>> GetAllRoomTypesAsync();
    Task<List<RoomTypeDto>> GetAvailableRoomTypesAsync(DateTime checkIn, DateTime checkOut);
    Task<bool> IsRoomTypeAvailableAsync(int roomTypeId, DateTime checkIn, DateTime checkOut);
    Task<decimal> CalculatePriceAsync(int roomTypeId, DateTime checkIn, DateTime checkOut, List<int> selectedServiceIds);
    Task<List<Service>> GetAllServicesAsync();
    Task<List<Guest>> GetAllGuestsAsync();
    Task<BookingDetailsDto?> GetBookingDetailsAsync(int bookingId);
}
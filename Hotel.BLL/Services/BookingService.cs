using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using Hotel.DomainModel.Enums;
using Hotel.Interfaces.DTO;
using Microsoft.EntityFrameworkCore;

namespace Hotel.BLL.Services;

public class BookingService : IBookingService
{
    private readonly HotelContext _context;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public BookingService(HotelContext context)
    {
        _context = context;
    }

    public async Task<List<BookingDto>> GetAllBookingsAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            return await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .OrderByDescending(b => b.CheckInDate)
                .Select(b => new BookingDto
                {
                    BookingId = b.BookingId,
                    GuestName = b.Guest != null ? b.Guest.FullName : "",
                    RoomNumber = b.Room != null ? b.Room.RoomNumber : "—",
                    CheckInDate = b.CheckInDate,
                    CheckOutDate = b.CheckOutDate,
                    Status = TranslateStatus(b.Status),
                    TotalPrice = b.TotalPrice
                })
                .ToListAsync();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task CreateBookingAsync(int guestId, int roomTypeId, DateTime checkIn, DateTime checkOut, decimal totalPrice, List<int> selectedServiceIds)
    {
        await _semaphore.WaitAsync();
        try
        {
            var booking = new Booking
            {
                GuestId = guestId,
                RoomTypeId = roomTypeId,
                CheckInDate = DateTime.SpecifyKind(checkIn.Date, DateTimeKind.Utc),
                CheckOutDate = DateTime.SpecifyKind(checkOut.Date, DateTimeKind.Utc),
                Status = BookingStatus.Booked,
                TotalPrice = totalPrice,
                GuestsCount = 1,
                UserId = 1
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            foreach (var serviceId in selectedServiceIds)
            {
                var service = await _context.Services.FindAsync(serviceId);
                if (service != null)
                {
                    _context.BookingServices.Add(new Hotel.DomainModel.Entities.BookingService
                    {
                        BookingId = booking.BookingId,
                        ServiceId = serviceId,
                        Quantity = 1,
                        TotalPrice = service.Price
                    });
                }
            }

            await _context.SaveChangesAsync();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task CheckInAsync(int bookingId)
    {
        await _semaphore.WaitAsync();
        try
        {
            var booking = await _context.Bookings
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking == null) return;

            if (booking.Room != null && booking.Room.CleanStatus == CleanStatus.Dirty)
                throw new Exception("Нельзя заселить в грязный номер!");

            var checkIn = DateTime.SpecifyKind(booking.CheckInDate, DateTimeKind.Utc);
            var checkOut = DateTime.SpecifyKind(booking.CheckOutDate, DateTimeKind.Utc);

            var room = await _context.Rooms
                .Where(r => r.TypeId == booking.RoomTypeId)
                .Where(r => r.OccupancyStatus != RoomStatus.Repair && r.CleanStatus == CleanStatus.Clean)
                .Where(r => !_context.Bookings.Any(b =>
                    b.RoomId == r.RoomId &&
                    b.Status != BookingStatus.Cancelled &&
                    b.CheckInDate < checkOut && b.CheckOutDate > checkIn))
                .FirstOrDefaultAsync();

            if (room == null)
                throw new Exception("Нет свободных чистых номеров данного типа!");

            booking.RoomId = room.RoomId;
            booking.Status = BookingStatus.CheckedIn;
            room.OccupancyStatus = RoomStatus.Occupied;

            int nights = (checkOut - checkIn).Days;
            if (nights >= 5)
            {
                for (int day = 3; day < nights; day += 3)
                {
                    _context.CleaningTasks.Add(new CleaningTask
                    {
                        RoomId = room.RoomId,
                        BookingId = booking.BookingId,
                        ScheduledDate = checkIn.AddDays(day),
                        Type = CleaningTaskType.intermediate,
                        Status = CleaningTaskStatus.pending
                    });
                }
            }

            _context.CleaningTasks.Add(new CleaningTask
            {
                RoomId = room.RoomId,
                BookingId = booking.BookingId,
                ScheduledDate = checkOut,
                Type = CleaningTaskType.checkout,
                Status = CleaningTaskStatus.pending
            });

            await _context.SaveChangesAsync();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task CheckOutAsync(int bookingId)
    {
        await _semaphore.WaitAsync();
        try
        {
            var booking = await _context.Bookings
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking == null || booking.Room == null) return;

            booking.Status = BookingStatus.CheckedOut;
            booking.Room.OccupancyStatus = RoomStatus.Free;
            booking.Room.CleanStatus = CleanStatus.Dirty;

            var checkoutTask = await _context.CleaningTasks
                .FirstOrDefaultAsync(t => t.BookingId == bookingId && t.Type == CleaningTaskType.checkout);

            if (checkoutTask != null)
            {
                checkoutTask.ScheduledDate = DateTime.SpecifyKind(DateTime.Now.Date, DateTimeKind.Utc);
            }
            else
            {
                _context.CleaningTasks.Add(new CleaningTask
                {
                    RoomId = booking.Room.RoomId,
                    BookingId = booking.BookingId,
                    ScheduledDate = DateTime.SpecifyKind(DateTime.Now.Date, DateTimeKind.Utc),
                    Type = CleaningTaskType.checkout,
                    Status = CleaningTaskStatus.pending
                });
            }

            await _context.SaveChangesAsync();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task CancelBookingAsync(int bookingId)
    {
        await _semaphore.WaitAsync();
        try
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking != null && booking.Status == BookingStatus.Booked)
            {
                booking.Status = BookingStatus.Cancelled;
                await _context.SaveChangesAsync();
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<RoomTypeDto>> GetAllRoomTypesAsync()
    {
        await _semaphore.WaitAsync();
        try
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
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<RoomTypeDto>> GetAvailableRoomTypesAsync(DateTime checkIn, DateTime checkOut)
    {
        await _semaphore.WaitAsync();
        try
        {
            var checkInUtc = DateTime.SpecifyKind(checkIn.Date, DateTimeKind.Utc);
            var checkOutUtc = DateTime.SpecifyKind(checkOut.Date, DateTimeKind.Utc);

            var types = await _context.RoomTypes.ToListAsync();
            var result = new List<RoomTypeDto>();

            foreach (var t in types)
            {
                int totalRooms = await _context.Rooms.CountAsync(r => r.TypeId == t.TypeId && r.OccupancyStatus != RoomStatus.Repair);
                int bookedRooms = await _context.Bookings.CountAsync(b =>
                    b.RoomTypeId == t.TypeId &&
                    b.Status != BookingStatus.Cancelled &&
                    b.CheckInDate < checkOutUtc && b.CheckOutDate > checkInUtc);

                if (bookedRooms < totalRooms)
                {
                    result.Add(new RoomTypeDto
                    {
                        RoomTypeId = t.TypeId,
                        Name = t.Name,
                        Description = t.Description,
                        BasePrice = t.PricePerNight,
                        Capacity = t.Capacity
                    });
                }
            }

            return result;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<bool> IsRoomTypeAvailableAsync(int roomTypeId, DateTime checkIn, DateTime checkOut)
    {
        await _semaphore.WaitAsync();
        try
        {
            var checkInUtc = DateTime.SpecifyKind(checkIn.Date, DateTimeKind.Utc);
            var checkOutUtc = DateTime.SpecifyKind(checkOut.Date, DateTimeKind.Utc);

            int totalRooms = await _context.Rooms.CountAsync(r => r.TypeId == roomTypeId && r.OccupancyStatus != RoomStatus.Repair);
            int bookedRooms = await _context.Bookings.CountAsync(b =>
                b.RoomTypeId == roomTypeId &&
                b.Status != BookingStatus.Cancelled &&
                b.CheckInDate < checkOutUtc && b.CheckOutDate > checkInUtc);

            return bookedRooms < totalRooms;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<decimal> CalculatePriceAsync(int roomTypeId, DateTime checkIn, DateTime checkOut, List<int> selectedServiceIds)
    {
        await _semaphore.WaitAsync();
        try
        {
            var type = await _context.RoomTypes.FindAsync(roomTypeId);
            if (type == null) return 0;

            int nights = (checkOut.Date - checkIn.Date).Days;
            if (nights <= 0) return 0;

            decimal roomPrice = type.PricePerNight * nights;
            decimal servicesPrice = 0;

            foreach (var serviceId in selectedServiceIds)
            {
                var service = await _context.Services.FindAsync(serviceId);
                if (service != null)
                {
                    bool isPerDay = service.Name == "Завтрак" || service.Name == "Парковка";
                    servicesPrice += isPerDay ? service.Price * nights : service.Price;
                }
            }

            return roomPrice + servicesPrice;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<Service>> GetAllServicesAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            return await _context.Services.ToListAsync();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<Guest>> GetAllGuestsAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            return await _context.Guests.ToListAsync();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<BookingDetailsDto?> GetBookingDetailsAsync(int bookingId)
    {
        await _semaphore.WaitAsync();
        try
        {
            var booking = await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .ThenInclude(r => r!.RoomType)
                .Include(b => b.RoomType) 
                .Include(b => b.BookingServices)
                .ThenInclude(bs => bs.Service)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking == null) return null;

            return new BookingDetailsDto
            {
                BookingId = booking.BookingId,
                GuestName = booking.Guest?.FullName ?? "—",
                GuestPhone = booking.Guest?.Phone ?? "—",
                RoomNumber = booking.Room?.RoomNumber ?? "Не назначен",
                RoomTypeName = booking.Room?.RoomType?.Name 
                            ?? booking.RoomType?.Name 
                            ?? "Не указан",
                CheckInDate = booking.CheckInDate,
                CheckOutDate = booking.CheckOutDate,
                TotalPrice = booking.TotalPrice,
                Status = TranslateStatus(booking.Status),
                Services = booking.BookingServices?.Select(bs => new ServiceDetailDto
                {
                    Name = bs.Service?.Name ?? "",
                    Quantity = bs.Quantity,
                    TotalPrice = bs.TotalPrice
                }).ToList() ?? new()
            };
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private static string TranslateStatus(BookingStatus status) => status switch
    {
        BookingStatus.Booked => "Забронирован",
        BookingStatus.CheckedIn => "Заселен",
        BookingStatus.CheckedOut => "Выехал",
        BookingStatus.Cancelled => "Отменен",
        _ => status.ToString()
    };
}
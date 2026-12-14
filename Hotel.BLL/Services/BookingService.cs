using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using Hotel.DomainModel.Enums;
using Hotel.Interfaces.DTO;
using Microsoft.EntityFrameworkCore;

namespace Hotel.BLL.Services;

public class BookingService : IBookingService
{
    private readonly HotelContext _context;

    public BookingService(HotelContext context)
    {
        _context = context;
    }

    public async Task<List<BookingDto>> GetAllBookingsAsync()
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

    public async Task CreateBookingAsync(int guestId, int roomTypeId, DateTime checkIn, DateTime checkOut, decimal totalPrice, List<int> selectedServiceIds)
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

        // Добавляем услуги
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

    public async Task CheckInAsync(int bookingId)
    {
        var booking = await _context.Bookings
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.BookingId == bookingId);

        if (booking == null) return;

        // Проверка на грязный номер
        if (booking.Room != null && booking.Room.CleanStatus == CleanStatus.Dirty)
            throw new Exception("Нельзя заселить в грязный номер!");

        var checkIn = DateTime.SpecifyKind(booking.CheckInDate, DateTimeKind.Utc);
        var checkOut = DateTime.SpecifyKind(booking.CheckOutDate, DateTimeKind.Utc);

        // Ищем свободный чистый номер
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

        // Создаем задачи на уборку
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

        // Задача на выездную уборку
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

    public async Task CheckOutAsync(int bookingId)
    {
        var booking = await _context.Bookings
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.BookingId == bookingId);

        if (booking == null || booking.Room == null) return;

        booking.Status = BookingStatus.CheckedOut;
        booking.Room.OccupancyStatus = RoomStatus.Free;
        booking.Room.CleanStatus = CleanStatus.Dirty;

        // Переносим задачу на выездную уборку на сегодня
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

    public async Task CancelBookingAsync(int bookingId)
    {
        var booking = await _context.Bookings.FindAsync(bookingId);
        if (booking != null && booking.Status == BookingStatus.Booked)
        {
            booking.Status = BookingStatus.Cancelled;
            await _context.SaveChangesAsync();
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
using Hotel.DAL.Data;
using Hotel.DomainModel.Entities;
using Hotel.DomainModel.Enums;
using Hotel.Interfaces.DTO;
using Microsoft.EntityFrameworkCore;
using Hotel.Interfaces.Services;

namespace Hotel.BLL.Services;

public class BookingService : IBookingService
{
    private readonly HotelContext _context; //через него работаем с бд
    private readonly SemaphoreSlim _semaphore = new(1, 1); //для защиты от || запросов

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
            _semaphore.Release(); //освобождаем симафор
        }
    }

    public async Task CreateBookingAsync(int guestId, int roomTypeId, DateTime checkIn, DateTime checkOut, decimal totalPrice, List<int> selectedServiceIds)
    {
        await _semaphore.WaitAsync();
        try
        {
            var booking = new Booking //создаем сущность брони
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
            //добавляем услуги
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
                .Include(b => b.Room) //подгружаем номер, если назначен
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking == null) return;//бронь не найдена - выход
            //назначен и грязный - незьзя заселить
            if (booking.Room != null && booking.Room.CleanStatus == CleanStatus.Dirty)
                throw new Exception("Нельзя заселить в грязный номер!");
            //конвертируем даты
            var checkIn = DateTime.SpecifyKind(booking.CheckInDate, DateTimeKind.Utc);
            var checkOut = DateTime.SpecifyKind(booking.CheckOutDate, DateTimeKind.Utc);
            //ищем свободный чистый номер нужного типа на эти даты
            var room = await _context.Rooms
                .Where(r => r.TypeId == booking.RoomTypeId)// Нужный тип
                // Не в ремонте и чистый
                .Where(r => r.OccupancyStatus != RoomStatus.Repair && r.CleanStatus == CleanStatus.Clean)
                .Where(r => !_context.Bookings.Any(b => // Нет активных броней на эти даты
                    b.RoomId == r.RoomId &&
                    b.Status != BookingStatus.Cancelled &&
                    b.CheckInDate < checkOut && b.CheckOutDate > checkIn))
                .FirstOrDefaultAsync();

            if (room == null)
                throw new Exception("Нет свободных чистых номеров данного типа!");
            // Назначаем номер брони
            booking.RoomId = room.RoomId;
            booking.Status = BookingStatus.CheckedIn;
            room.OccupancyStatus = RoomStatus.Occupied;
            // Количество ночей
            int nights = (checkOut - checkIn).Days;
            //промежуточные уборки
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
                        Status = CleaningTaskStatus.pending//ожидает
                    });
                }
            }
            // Всегда создаём задачу на выездную уборку (в день выезда)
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
            // Ищем задачу выездной уборки для этой брони
            var checkoutTask = await _context.CleaningTasks
                .FirstOrDefaultAsync(t => t.BookingId == bookingId && t.Type == CleaningTaskType.checkout);

            if (checkoutTask != null)
            {// Если задача есть — переносим на сегодня (гость выехал раньше)
                checkoutTask.ScheduledDate = DateTime.SpecifyKind(DateTime.Now.Date, DateTimeKind.Utc);
            }
            else
            {
                _context.CleaningTasks.Add(new CleaningTask
                {// Если задачи нет — создаём новую на сегодня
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
    // Отмена брони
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
    // Получение всех типов номеров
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
    // Проверка доступности типа номера на даты
    public async Task<bool> IsRoomTypeAvailableAsync(int roomTypeId, DateTime checkIn, DateTime checkOut)
    {
        await _semaphore.WaitAsync();
        try
        {
            var checkInUtc = DateTime.SpecifyKind(checkIn.Date, DateTimeKind.Utc);
            var checkOutUtc = DateTime.SpecifyKind(checkOut.Date, DateTimeKind.Utc);
            // Всего номеров типа
            int totalRooms = await _context.Rooms.CountAsync(r => r.TypeId == roomTypeId && r.OccupancyStatus != RoomStatus.Repair);
            // Активных броней на эти даты
            int bookedRooms = await _context.Bookings.CountAsync(b =>
                b.RoomTypeId == roomTypeId &&
                b.Status != BookingStatus.Cancelled &&
                b.CheckInDate < checkOutUtc && b.CheckOutDate > checkInUtc);
            // Доступно, если броней меньше, чем номеров
            return bookedRooms < totalRooms;
        }
        finally
        {
            _semaphore.Release();
        }
    }
    // Расчёт стоимости (номер × ночи + услуги)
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
                {// Ежедневные услуги (Завтрак, Парковка) умножаем на ночи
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
    // Получение всех услуг (для выбора в брони)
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
    // Получение всех гостей (для выбора в брони)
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
    // Получение деталей брони (для окна «Подробнее»)
    public async Task<BookingDetailsDto?> GetBookingDetailsAsync(int bookingId)
    {
        await _semaphore.WaitAsync();
        try
        {
            // Находим бронь с гостей, номером, типом номера, услугами
            var booking = await _context.Bookings
                .Include(b => b.Guest)// Гость
                .Include(b => b.Room)// Номер
                .ThenInclude(r => r!.RoomType) // Тип номера (из номера)
                .Include(b => b.RoomType)// Тип номера (из брони)
                .Include(b => b.BookingServices)// Услуги
                .ThenInclude(bs => bs.Service)// Названия услуг
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking == null) return null;

            return new BookingDetailsDto
            {
                BookingId = booking.BookingId,
                GuestName = booking.Guest?.FullName ?? "—", // ФИО гостя
                GuestPhone = booking.Guest?.Phone ?? "—",// Телефон
                RoomNumber = booking.Room?.RoomNumber ?? "Не назначен", // Номер (или «Не назначен»)
                RoomTypeName = booking.Room?.RoomType?.Name // Тип номера (из номера)
                            ?? booking.RoomType?.Name // или из брони
                            ?? "Не указан",// или «Не указан»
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
    // Перевод enum BookingStatus в русскую строку
    private static string TranslateStatus(BookingStatus status) => status switch
    {
        BookingStatus.Booked => "Забронирован",
        BookingStatus.CheckedIn => "Заселен",
        BookingStatus.CheckedOut => "Выехал",
        BookingStatus.Cancelled => "Отменен",
        _ => status.ToString()
    };
}
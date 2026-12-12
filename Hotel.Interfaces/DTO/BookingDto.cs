using System;

namespace Hotel.Interfaces.DTO;

public class BookingDto
{
    public int BookingId { get; set; }
    public string GuestName { get; set; } = "";
    public string RoomNumber { get; set; } = "";
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public string Status { get; set; } = "";
    public decimal TotalPrice { get; set; }

    // Свойства для управления видимостью кнопок в интерфейсе
    public bool IsCanCheckIn => Status == "Забронирован";
    public bool IsCanCheckOut => Status == "Заселен";
    public bool IsCanCancel => Status == "Забронирован";
}
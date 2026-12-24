namespace Hotel.Interfaces.DTO;

public class BookingDetailsDto
{
    public int BookingId { get; set; }
    public string GuestName { get; set; } = "";
    public string GuestPhone { get; set; } = "";
    public string RoomNumber { get; set; } = "Не назначен";
    public string RoomTypeName { get; set; } = "";
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "";
    public List<ServiceDetailDto> Services { get; set; } = new();
}

public class ServiceDetailDto
{
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
}
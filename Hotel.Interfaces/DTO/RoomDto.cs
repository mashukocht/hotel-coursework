namespace Hotel.Interfaces.DTO;

public class RoomDto
{
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = "";
    public int Floor { get; set; }
    public int RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = "";
    public string Status { get; set; } = "";       // "Свободен", "Занят", "Ремонт"
    public string CleanStatus { get; set; } = "";  // "Чисто", "Грязно"
    public string? Notes { get; set; }
}
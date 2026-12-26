namespace Hotel.Interfaces.DTO;

public class RoomTypeDto
{
    public int RoomTypeId { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
    public int Capacity { get; set; }
    public string PhotoPath { get; set; } = "";
    public int AvailableRooms { get; set; }
    public int TotalRooms { get; set; }

    public string AvailableInfo => $"Свободно: {AvailableRooms} из {TotalRooms}";
}
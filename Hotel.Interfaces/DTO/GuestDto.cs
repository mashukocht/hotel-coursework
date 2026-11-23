public class GuestDto
{
    public int GuestId { get; set; }
    public string FullName { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public DateTime? BirthDate { get; set; }
    public string RoomNumber { get; set; } = ""; 
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel.DomainModel.Entities;

[Table("room_types")]
public class RoomType
{
    [Key]
    [Column("type_id")]
    public int TypeId { get; set; }

    [Required]
    [StringLength(50)]
    [Column("name")]
    public string Name { get; set; } = "";

    [Column("price_per_night", TypeName = "numeric(10,2)")]
    public decimal PricePerNight { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("capacity")]
    public int Capacity { get; set; }

    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
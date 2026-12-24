using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hotel.DomainModel.Enums;

namespace Hotel.DomainModel.Entities;

[Table("rooms")]
public class Room
{
    [Key]
    [Column("room_id")]
    public int RoomId { get; set; }

    [Required]
    [StringLength(20)]
    [Column("room_number")]
    public string RoomNumber { get; set; } = "";

    [Column("photo")]
    public string? Photo { get; set; }

    [Column("occupancy_status")]
    public RoomStatus OccupancyStatus { get; set; } = RoomStatus.Free;

    [Column("clean_status")]
    public CleanStatus CleanStatus { get; set; } = CleanStatus.Clean;

    [Column("last_clean_date")]
    public DateTime? LastCleanDate { get; set; }

    [Column("type_id")]
    public int TypeId { get; set; }

    [Column("floor")]
    public int Floor { get; set; }

    [Column("notes")]
    public string? Notes { get; set; }

    [ForeignKey("TypeId")]
    public RoomType? RoomType { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
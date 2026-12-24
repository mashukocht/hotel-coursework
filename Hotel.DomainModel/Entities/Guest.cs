using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel.DomainModel.Entities;

[Table("guests")]
public class Guest
{
    [Key]
    [Column("guest_id")]
    public int GuestId { get; set; }

    [Required]
    [StringLength(100)]
    [Column("full_name")]
    public string FullName { get; set; } = "";

    [StringLength(20)]
    [Column("phone")]
    public string? Phone { get; set; }

    [StringLength(100)]
    [Column("email")]
    public string? Email { get; set; }

    [Column("birth_date")]
    public DateTime? BirthDate { get; set; }

    [NotMapped]
    public string DisplayName => string.IsNullOrWhiteSpace(Phone) 
        ? FullName 
        : $"{FullName} ({Phone})";

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
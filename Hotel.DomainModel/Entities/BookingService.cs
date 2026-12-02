using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel.DomainModel.Entities;

[Table("booking_services")]
public class BookingService
{
    [Column("booking_id")]
    public int BookingId { get; set; }

    [ForeignKey("BookingId")]
    public Booking? Booking { get; set; }

    [Column("service_id")]
    public int ServiceId { get; set; }

    [ForeignKey("ServiceId")]
    public Service? Service { get; set; }

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("total_price", TypeName = "numeric(10,2)")]
    public decimal TotalPrice { get; set; }
}
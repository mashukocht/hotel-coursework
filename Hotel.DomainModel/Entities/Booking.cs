using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hotel.DomainModel.Enums;

namespace Hotel.DomainModel.Entities;

[Table("bookings")]
public class Booking
{
    [Key]
    [Column("booking_id")]
    public int BookingId { get; set; }

    [Column("check_in_date")]
    public DateTime CheckInDate { get; set; }

    [Column("check_out_date")]
    public DateTime CheckOutDate { get; set; }

    [Column("guests_count")]
    public int GuestsCount { get; set; }

    [Column("total_price", TypeName = "numeric(10,2)")]
    public decimal TotalPrice { get; set; }

    [Column("booking_status")]
    public BookingStatus Status { get; set; } = BookingStatus.Booked;

    [Column("guest_id")]
    public int GuestId { get; set; }

    [ForeignKey("GuestId")]
    public Guest? Guest { get; set; }

    [Column("room_id")]
    public int? RoomId { get; set; }

    [ForeignKey("RoomId")]
    public Room? Room { get; set; }

    [Column("room_type_id")]
    public int? RoomTypeId { get; set; }

    [ForeignKey("RoomTypeId")]
    public RoomType? RoomType { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [ForeignKey("UserId")]
    public User? User { get; set; }

    public ICollection<BookingService> BookingServices { get; set; } = new List<BookingService>();
}
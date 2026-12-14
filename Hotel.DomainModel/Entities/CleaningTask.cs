using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Hotel.DomainModel.Enums;

namespace Hotel.DomainModel.Entities;

[Table("cleaning_tasks")]
public class CleaningTask
{
    [Key]
    [Column("task_id")]
    public int TaskId { get; set; }

    [Column("room_id")]
    public int RoomId { get; set; }

    [ForeignKey("RoomId")]
    public Room? Room { get; set; }

    [Column("booking_id")]
    public int? BookingId { get; set; }

    [ForeignKey("BookingId")]
    public Booking? Booking { get; set; }

    [Column("scheduled_date")]
    public DateTime ScheduledDate { get; set; }

    [Column("type")]
    public CleaningTaskType Type { get; set; } = CleaningTaskType.intermediate;

    [Column("status")]
    public CleaningTaskStatus Status { get; set; } = CleaningTaskStatus.pending;

    [Column("completed_at")]
    public DateTime? CompletedAt { get; set; }
}
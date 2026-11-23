using Hotel.DomainModel.Entities;
using Microsoft.EntityFrameworkCore;

namespace Hotel.DAL.Data;

public class HotelContext : DbContext
{
    public DbSet<Room> Rooms { get; set; }
    public DbSet<RoomType> RoomTypes { get; set; }
    public DbSet<Guest> Guests { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Service> Services { get; set; }

    public HotelContext(DbContextOptions<HotelContext> options) : base(options)
    {
    }
}
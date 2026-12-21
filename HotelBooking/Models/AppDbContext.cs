using Microsoft.EntityFrameworkCore;

namespace HotelMs.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Room>().HasMany(x => x.bookings).WithOne(x => x.Room).HasForeignKey(x => x.RoomId);
            modelBuilder.Entity<Customer>().HasMany(x => x.bookings).WithOne(x => x.Customer).HasForeignKey(x => x.CustomerId);

        }

        public DbSet<Room> rooms { get; set; }
        public DbSet<Customer> customers { get; set; }
        public DbSet<Booking> bookings { get; set; }


    }
}

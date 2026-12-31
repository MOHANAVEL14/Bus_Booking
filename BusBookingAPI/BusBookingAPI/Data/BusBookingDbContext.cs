using BusBookingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BusBookingAPI.Data
{
    public class BusBookingDbContext : DbContext
    {
        public BusBookingDbContext(DbContextOptions<BusBookingDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Bus> Buses { get; set; } = null!;
        public DbSet<BusTrip> BusTrips { get; set; } = null!;
        public DbSet<TripSeat> TripSeats { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;
        public DbSet<BookingSeat> BookingSeats { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(u => u.Email)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.HasIndex(u => u.Email)
                    .IsUnique();

                entity.Property(u => u.PasswordHash)
                    .IsRequired();

                entity.Property(u => u.Role)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValue("User");

                entity.Property(u => u.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Bus>(entity =>
            {
                entity.HasKey(bus => bus.Id);
                entity.HasIndex(bus => bus.RegistrationNumber).IsUnique();
                entity.Property(bus => bus.RegistrationNumber).IsRequired().HasMaxLength(20);
                entity.Property(bus => bus.OperatorName).IsRequired().HasMaxLength(150);
                entity.Property(bus => bus.BusType).IsRequired().HasMaxLength(50);
                entity.Property(bus => bus.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<BusTrip>(entity =>
            {
                entity.HasKey(trip => trip.Id);
                entity.HasIndex(trip => new { trip.Source, trip.Destination, trip.DepartureTime });
                entity.Property(trip => trip.Source).IsRequired().HasMaxLength(100);
                entity.Property(trip => trip.Destination).IsRequired().HasMaxLength(100);
                entity.Property(trip => trip.Fare).HasPrecision(10, 2);
                entity.Property(trip => trip.Status).IsRequired().HasMaxLength(30).HasDefaultValue("Scheduled");
                entity.Property(trip => trip.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasOne(trip => trip.Bus)
                    .WithMany(bus => bus.Trips)
                    .HasForeignKey(trip => trip.BusId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TripSeat>(entity =>
            {
                entity.HasKey(seat => seat.Id);
                entity.HasIndex(seat => new { seat.BusTripId, seat.SeatNumber }).IsUnique();
                entity.Property(seat => seat.SeatNumber).IsRequired().HasMaxLength(10);
                entity.HasOne(seat => seat.BusTrip)
                    .WithMany(trip => trip.Seats)
                    .HasForeignKey(seat => seat.BusTripId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasKey(booking => booking.Id);
                entity.HasIndex(booking => booking.BookingReference).IsUnique();
                entity.HasIndex(booking => new { booking.UserId, booking.CreatedAt });
                entity.Property(booking => booking.BookingReference).IsRequired().HasMaxLength(36);
                entity.Property(booking => booking.TotalAmount).HasPrecision(10, 2);
                entity.Property(booking => booking.Status).IsRequired().HasMaxLength(30).HasDefaultValue("Confirmed");
                entity.Property(booking => booking.CancellationReason).HasMaxLength(500);
                entity.Property(booking => booking.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.HasOne(booking => booking.User)
                    .WithMany()
                    .HasForeignKey(booking => booking.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(booking => booking.BusTrip)
                    .WithMany(trip => trip.Bookings)
                    .HasForeignKey(booking => booking.BusTripId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<BookingSeat>(entity =>
            {
                entity.HasKey(seat => seat.Id);
                entity.HasIndex(seat => new { seat.BookingId, seat.TripSeatId }).IsUnique();
                entity.Property(seat => seat.FareAtBooking).HasPrecision(10, 2);
                entity.HasOne(seat => seat.Booking)
                    .WithMany(booking => booking.Seats)
                    .HasForeignKey(seat => seat.BookingId)
                    .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(seat => seat.TripSeat)
                    .WithMany(tripSeat => tripSeat.BookingSeats)
                    .HasForeignKey(seat => seat.TripSeatId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}

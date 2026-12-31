using System.Data;
using BusBookingAPI.Data;
using BusBookingAPI.DTOs;
using BusBookingAPI.Interfaces;
using BusBookingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BusBookingAPI.Services
{
    public class BookingService : IBookingService
    {
        private readonly BusBookingDbContext _dbContext;
        private readonly ILogger<BookingService> _logger;

        public BookingService(BusBookingDbContext dbContext, ILogger<BookingService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<ServiceResult<BookingDto>> CreateBookingAsync(
            int userId,
            BookingCreateDto request,
            CancellationToken cancellationToken = default)
        {
            if (request.TripSeatIds.Count == 0 || request.TripSeatIds.Count != request.TripSeatIds.Distinct().Count())
            {
                return Failure<BookingDto>(StatusCodes.Status400BadRequest, "Select one or more distinct seats.");
            }

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

            var trip = await _dbContext.BusTrips
                .FromSqlInterpolated($"SELECT * FROM [BusTrips] WITH (UPDLOCK, HOLDLOCK) WHERE [Id] = {request.BusTripId}")
                .Include(item => item.Bus)
                .FirstOrDefaultAsync(cancellationToken);
            if (trip is null)
            {
                return Failure<BookingDto>(StatusCodes.Status404NotFound, "Trip not found.");
            }

            if (trip.Status != "Scheduled" || !trip.Bus.IsActive || trip.DepartureTime <= DateTimeOffset.UtcNow)
            {
                return Failure<BookingDto>(StatusCodes.Status409Conflict, "This trip is not available for booking.");
            }

            var seats = await _dbContext.TripSeats
                .Where(seat => seat.BusTripId == trip.Id && request.TripSeatIds.Contains(seat.Id))
                .Include(seat => seat.BookingSeats)
                    .ThenInclude(bookingSeat => bookingSeat.Booking)
                .ToListAsync(cancellationToken);

            if (seats.Count != request.TripSeatIds.Count)
            {
                return Failure<BookingDto>(StatusCodes.Status400BadRequest, "One or more selected seats do not belong to this trip.");
            }

            if (seats.Any(seat => seat.BookingSeats.Any(bookingSeat => bookingSeat.Booking.Status == "Confirmed")))
            {
                return Failure<BookingDto>(StatusCodes.Status409Conflict, "One or more selected seats are no longer available.");
            }

            var booking = new Booking
            {
                BookingReference = Guid.NewGuid().ToString("N"),
                UserId = userId,
                BusTripId = trip.Id,
                TotalAmount = trip.Fare * seats.Count,
                Status = "Confirmed",
                CreatedAt = DateTime.UtcNow,
                Seats = seats.Select(seat => new BookingSeat
                {
                    TripSeatId = seat.Id,
                    FareAtBooking = trip.Fare
                }).ToList()
            };

            _dbContext.Bookings.Add(booking);
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch (DbUpdateException exception)
            {
                _logger.LogWarning(exception, "Booking for trip {TripId} failed while saving seats.", trip.Id);
                return Failure<BookingDto>(StatusCodes.Status409Conflict, "The selected seats could not be booked. Please search again and retry.");
            }

            _logger.LogInformation("Booking {BookingId} was created for user {UserId}.", booking.Id, userId);
            return Success(ToDto(booking), "Booking confirmed.", StatusCodes.Status201Created);
        }

        public async Task<IReadOnlyList<BookingDto>> GetUserBookingsAsync(int userId, CancellationToken cancellationToken = default)
        {
            var bookings = await _dbContext.Bookings
                .AsNoTracking()
                .Where(booking => booking.UserId == userId)
                .Include(booking => booking.BusTrip)
                    .ThenInclude(trip => trip.Bus)
                .Include(booking => booking.Seats)
                    .ThenInclude(seat => seat.TripSeat)
                .OrderByDescending(booking => booking.CreatedAt)
                .ToListAsync(cancellationToken);

            return bookings.Select(ToDto).ToArray();
        }

        public async Task<ServiceResult<BookingDto>> GetBookingAsync(
            int bookingId,
            int userId,
            CancellationToken cancellationToken = default)
        {
            var booking = await GetOwnedBookingQuery(bookingId, userId)
                .FirstOrDefaultAsync(cancellationToken);

            return booking is null
                ? Failure<BookingDto>(StatusCodes.Status404NotFound, "Booking not found.")
                : Success(ToDto(booking), "Booking retrieved successfully.");
        }

        public async Task<ServiceResult<BookingDto>> CancelBookingAsync(
            int bookingId,
            int userId,
            BookingCancellationDto request,
            CancellationToken cancellationToken = default)
        {
            var booking = await _dbContext.Bookings
                .Include(item => item.BusTrip)
                    .ThenInclude(trip => trip.Bus)
                .Include(item => item.Seats)
                    .ThenInclude(seat => seat.TripSeat)
                .FirstOrDefaultAsync(item => item.Id == bookingId && item.UserId == userId, cancellationToken);

            if (booking is null)
            {
                return Failure<BookingDto>(StatusCodes.Status404NotFound, "Booking not found.");
            }

            if (booking.Status != "Confirmed")
            {
                return Failure<BookingDto>(StatusCodes.Status409Conflict, "This booking is not active and cannot be cancelled.");
            }

            if (booking.BusTrip.DepartureTime <= DateTimeOffset.UtcNow)
            {
                return Failure<BookingDto>(StatusCodes.Status409Conflict, "A booking cannot be cancelled after the trip has departed.");
            }

            booking.Status = "Cancelled";
            booking.CancelledAt = DateTime.UtcNow;
            booking.CancellationReason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Booking {BookingId} was cancelled by user {UserId}.", bookingId, userId);
            return Success(ToDto(booking), "Booking cancelled successfully.");
        }

        private IQueryable<Booking> GetOwnedBookingQuery(int bookingId, int userId) =>
            _dbContext.Bookings
                .AsNoTracking()
                .Where(booking => booking.Id == bookingId && booking.UserId == userId)
                .Include(booking => booking.BusTrip)
                    .ThenInclude(trip => trip.Bus)
                .Include(booking => booking.Seats)
                    .ThenInclude(seat => seat.TripSeat);

        private static BookingDto ToDto(Booking booking) => new(
            booking.Id,
            booking.BookingReference,
            booking.Status,
            booking.TotalAmount,
            booking.CreatedAt,
            booking.CancelledAt,
            booking.CancellationReason,
            new BookingTripDto(
                booking.BusTrip.Id,
                new BusDto(
                    booking.BusTrip.Bus.Id,
                    booking.BusTrip.Bus.RegistrationNumber,
                    booking.BusTrip.Bus.OperatorName,
                    booking.BusTrip.Bus.BusType,
                    booking.BusTrip.Bus.SeatCapacity,
                    booking.BusTrip.Bus.IsActive),
                booking.BusTrip.Source,
                booking.BusTrip.Destination,
                booking.BusTrip.DepartureTime,
                booking.BusTrip.ArrivalTime),
            booking.Seats
                .OrderBy(seat => seat.TripSeat.SeatNumber)
                .Select(seat => seat.TripSeat.SeatNumber)
                .ToArray());

        private static ServiceResult<T> Success<T>(T data, string message, int statusCode = StatusCodes.Status200OK) =>
            new(true, statusCode, message, data);

        private static ServiceResult<T> Failure<T>(int statusCode, string message) =>
            new(false, statusCode, message);
    }
}

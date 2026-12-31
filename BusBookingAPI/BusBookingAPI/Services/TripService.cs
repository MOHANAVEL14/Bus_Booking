using BusBookingAPI.Data;
using BusBookingAPI.DTOs;
using BusBookingAPI.Interfaces;
using BusBookingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BusBookingAPI.Services
{
    public class TripService : ITripService
    {
        private readonly BusBookingDbContext _dbContext;
        private readonly ILogger<TripService> _logger;

        public TripService(BusBookingDbContext dbContext, ILogger<TripService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<IReadOnlyList<TripSummaryDto>> GetTripsAsync(
            bool includeAll = false,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.BusTrips.AsNoTracking();

            if (!includeAll)
            {
                var now = DateTimeOffset.UtcNow;
                query = query.Where(trip =>
                    trip.Status == "Scheduled"
                    && trip.Bus.IsActive
                    && trip.DepartureTime > now);
            }

            return await query
                .OrderBy(trip => trip.DepartureTime)
                .Select(trip => new TripSummaryDto(
                    trip.Id,
                    trip.BusId,
                    trip.Bus.RegistrationNumber,
                    trip.Bus.OperatorName,
                    trip.Bus.BusType,
                    trip.Source,
                    trip.Destination,
                    trip.DepartureTime,
                    trip.ArrivalTime,
                    trip.Fare,
                    trip.Seats.Count(seat => !seat.BookingSeats.Any(bookingSeat => bookingSeat.Booking.Status == "Confirmed")),
                    trip.Status))
                .ToListAsync(cancellationToken);
        }

        public async Task<ServiceResult<IReadOnlyList<TripSeatDto>>> GetTripSeatsAsync(
            int tripId,
            CancellationToken cancellationToken = default)
        {
            var exists = await _dbContext.BusTrips
                .AsNoTracking()
                .AnyAsync(trip => trip.Id == tripId, cancellationToken);

            if (!exists)
            {
                return Failure<IReadOnlyList<TripSeatDto>>(StatusCodes.Status404NotFound, "Trip not found.");
            }

            var seats = await _dbContext.TripSeats
                .AsNoTracking()
                .Where(seat => seat.BusTripId == tripId)
                .Select(seat => new TripSeatDto(
                    seat.Id,
                    seat.SeatNumber,
                    !seat.BookingSeats.Any(bookingSeat => bookingSeat.Booking.Status == "Confirmed")))
                .ToListAsync(cancellationToken);

            var orderedSeats = seats
                .OrderBy(seat => int.TryParse(seat.SeatNumber, out var number) ? number : int.MaxValue)
                .ThenBy(seat => seat.SeatNumber)
                .ToArray();

            return Success<IReadOnlyList<TripSeatDto>>(orderedSeats, "Trip seats retrieved successfully.");
        }

        public async Task<ServiceResult<IReadOnlyList<TripSearchResultDto>>> SearchTripsAsync(
            TripSearchDto request,
            CancellationToken cancellationToken = default)
        {
            var source = request.Source.Trim();
            var destination = request.Destination.Trim();
            if (string.Equals(source, destination, StringComparison.OrdinalIgnoreCase))
            {
                return Failure<IReadOnlyList<TripSearchResultDto>>(StatusCodes.Status400BadRequest, "Source and destination must be different.");
            }

            if (request.TravelDate < DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return Failure<IReadOnlyList<TripSearchResultDto>>(StatusCodes.Status400BadRequest, "Travel date cannot be in the past.");
            }

            var start = new DateTimeOffset(request.TravelDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc));
            var end = start.AddDays(1);
            var trips = await _dbContext.BusTrips
                .AsNoTracking()
                .Where(trip => trip.Status == "Scheduled"
                    && trip.Bus.IsActive
                    && trip.Source.ToLower() == source.ToLower()
                    && trip.Destination.ToLower() == destination.ToLower()
                    && trip.DepartureTime >= start
                    && trip.DepartureTime < end)
                .OrderBy(trip => trip.DepartureTime)
                .Select(trip => new TripSearchResultDto(
                    trip.Id,
                    trip.BusId,
                    trip.Bus.RegistrationNumber,
                    trip.Bus.OperatorName,
                    trip.Bus.BusType,
                    trip.Source,
                    trip.Destination,
                    trip.DepartureTime,
                    trip.ArrivalTime,
                    trip.Fare,
                    trip.Seats.Count(seat => !seat.BookingSeats.Any(bookingSeat => bookingSeat.Booking.Status == "Confirmed"))))
                .ToListAsync(cancellationToken);

            return Success<IReadOnlyList<TripSearchResultDto>>(trips, "Trips retrieved successfully.");
        }

        public async Task<ServiceResult<TripDetailsDto>> GetTripAsync(int tripId, CancellationToken cancellationToken = default)
        {
            var trip = await _dbContext.BusTrips
                .AsNoTracking()
                .Include(item => item.Bus)
                .Include(item => item.Seats)
                    .ThenInclude(seat => seat.BookingSeats)
                        .ThenInclude(bookingSeat => bookingSeat.Booking)
                .FirstOrDefaultAsync(item => item.Id == tripId, cancellationToken);

            if (trip is null)
            {
                return Failure<TripDetailsDto>(StatusCodes.Status404NotFound, "Trip not found.");
            }

            return Success(ToDetailsDto(trip), "Trip retrieved successfully.");
        }

        public async Task<ServiceResult<TripDetailsDto>> CreateTripAsync(TripWriteDto request, CancellationToken cancellationToken = default)
        {
            var validation = ValidateSchedule(request);
            if (validation is not null)
            {
                return Failure<TripDetailsDto>(StatusCodes.Status400BadRequest, validation);
            }

            if (request.DepartureTime <= DateTimeOffset.UtcNow)
            {
                return Failure<TripDetailsDto>(StatusCodes.Status400BadRequest, "Departure time must be in the future.");
            }

            var bus = await _dbContext.Buses.FirstOrDefaultAsync(item => item.Id == request.BusId && item.IsActive, cancellationToken);
            if (bus is null)
            {
                return Failure<TripDetailsDto>(StatusCodes.Status404NotFound, "Active bus not found.");
            }

            var trip = new BusTrip
            {
                BusId = bus.Id,
                Bus = bus,
                Source = request.Source.Trim(),
                Destination = request.Destination.Trim(),
                DepartureTime = request.DepartureTime,
                ArrivalTime = request.ArrivalTime,
                Fare = request.Fare,
                Status = request.Status,
                CreatedAt = DateTime.UtcNow,
                Seats = Enumerable.Range(1, bus.SeatCapacity)
                    .Select(number => new TripSeat { SeatNumber = number.ToString(System.Globalization.CultureInfo.InvariantCulture) })
                    .ToList()
            };

            _dbContext.BusTrips.Add(trip);
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Trip {TripId} was created for bus {BusId}.", trip.Id, bus.Id);
            return Success(ToDetailsDto(trip), "Trip created successfully.", StatusCodes.Status201Created);
        }

        public async Task<ServiceResult<TripDetailsDto>> UpdateTripAsync(int tripId, TripWriteDto request, CancellationToken cancellationToken = default)
        {
            var validation = ValidateSchedule(request);
            if (validation is not null)
            {
                return Failure<TripDetailsDto>(StatusCodes.Status400BadRequest, validation);
            }

            var trip = await _dbContext.BusTrips
                .Include(item => item.Bus)
                .Include(item => item.Seats)
                    .ThenInclude(seat => seat.BookingSeats)
                        .ThenInclude(bookingSeat => bookingSeat.Booking)
                .FirstOrDefaultAsync(item => item.Id == tripId, cancellationToken);

            if (trip is null)
            {
                return Failure<TripDetailsDto>(StatusCodes.Status404NotFound, "Trip not found.");
            }

            if (trip.BusId != request.BusId)
            {
                return Failure<TripDetailsDto>(StatusCodes.Status409Conflict, "A trip's bus cannot be changed after its seats have been created.");
            }

            if (request.Status is "Scheduled" or "Cancelled" && request.DepartureTime <= DateTimeOffset.UtcNow)
            {
                return Failure<TripDetailsDto>(StatusCodes.Status400BadRequest, "Scheduled or cancelled trips must have a future departure time.");
            }

            if (request.Status == "Completed" && request.ArrivalTime > DateTimeOffset.UtcNow)
            {
                return Failure<TripDetailsDto>(StatusCodes.Status400BadRequest, "A trip can only be marked completed after its arrival time.");
            }

            if (request.Status == "Cancelled" && await _dbContext.Bookings.AnyAsync(
                    booking => booking.BusTripId == tripId && booking.Status == "Confirmed", cancellationToken))
            {
                return Failure<TripDetailsDto>(StatusCodes.Status409Conflict, "A trip with confirmed bookings cannot be cancelled.");
            }

            trip.Source = request.Source.Trim();
            trip.Destination = request.Destination.Trim();
            trip.DepartureTime = request.DepartureTime;
            trip.ArrivalTime = request.ArrivalTime;
            trip.Fare = request.Fare;
            trip.Status = request.Status;

            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Trip {TripId} was updated.", tripId);
            return Success(ToDetailsDto(trip), "Trip updated successfully.");
        }

        private static string? ValidateSchedule(TripWriteDto request)
        {
            if (request.ArrivalTime <= request.DepartureTime)
            {
                return "Arrival time must be later than departure time.";
            }

            if (string.Equals(request.Source.Trim(), request.Destination.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return "Source and destination must be different.";
            }

            return null;
        }

        private static TripDetailsDto ToDetailsDto(BusTrip trip) => new(
            trip.Id,
            new BusDto(
                trip.Bus.Id,
                trip.Bus.RegistrationNumber,
                trip.Bus.OperatorName,
                trip.Bus.BusType,
                trip.Bus.SeatCapacity,
                trip.Bus.IsActive),
            trip.Source,
            trip.Destination,
            trip.DepartureTime,
            trip.ArrivalTime,
            trip.Fare,
            trip.Status,
            trip.Seats
                .Where(seat => !seat.BookingSeats.Any(bookingSeat => bookingSeat.Booking.Status == "Confirmed"))
                .OrderBy(seat => seat.SeatNumber)
                .Select(seat => seat.SeatNumber)
                .ToArray());

        private static ServiceResult<T> Success<T>(T data, string message, int statusCode = StatusCodes.Status200OK) =>
            new(true, statusCode, message, data);

        private static ServiceResult<T> Failure<T>(int statusCode, string message) =>
            new(false, statusCode, message);
    }
}

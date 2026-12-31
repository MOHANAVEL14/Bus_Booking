using BusBookingAPI.Data;
using BusBookingAPI.DTOs;
using BusBookingAPI.Interfaces;
using BusBookingAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BusBookingAPI.Services
{
    public class BusService : IBusService
    {
        private readonly BusBookingDbContext _dbContext;
        private readonly ILogger<BusService> _logger;

        public BusService(BusBookingDbContext dbContext, ILogger<BusService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<IReadOnlyList<BusDto>> GetBusesAsync(CancellationToken cancellationToken = default) =>
            await _dbContext.Buses
                .AsNoTracking()
                .Where(bus => bus.IsActive)
                .OrderBy(bus => bus.OperatorName)
                .ThenBy(bus => bus.RegistrationNumber)
                .Select(bus => new BusDto(
                    bus.Id,
                    bus.RegistrationNumber,
                    bus.OperatorName,
                    bus.BusType,
                    bus.SeatCapacity,
                    bus.IsActive))
                .ToListAsync(cancellationToken);

        public async Task<ServiceResult<BusDto>> GetBusAsync(int busId, CancellationToken cancellationToken = default)
        {
            var bus = await _dbContext.Buses.AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == busId && item.IsActive, cancellationToken);

            return bus is null
                ? Failure<BusDto>(StatusCodes.Status404NotFound, "Bus not found.")
                : Success(ToDto(bus), "Bus retrieved successfully.");
        }

        public async Task<ServiceResult<BusDto>> CreateBusAsync(BusWriteDto request, CancellationToken cancellationToken = default)
        {
            var registrationNumber = NormalizeRegistration(request.RegistrationNumber);
            if (await _dbContext.Buses.AnyAsync(bus => bus.RegistrationNumber == registrationNumber, cancellationToken))
            {
                return Failure<BusDto>(StatusCodes.Status409Conflict, "A bus with this registration number already exists.");
            }

            var bus = new Bus
            {
                RegistrationNumber = registrationNumber,
                OperatorName = request.OperatorName.Trim(),
                BusType = request.BusType.Trim(),
                SeatCapacity = request.SeatCapacity,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.Buses.Add(bus);
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception)
            {
                _logger.LogWarning(exception, "Could not create bus with registration {RegistrationNumber}.", registrationNumber);
                return Failure<BusDto>(StatusCodes.Status409Conflict, "A bus with this registration number already exists.");
            }

            _logger.LogInformation("Bus {BusId} was created.", bus.Id);
            return Success(ToDto(bus), "Bus created successfully.", StatusCodes.Status201Created);
        }

        public async Task<ServiceResult<BusDto>> UpdateBusAsync(int busId, BusWriteDto request, CancellationToken cancellationToken = default)
        {
            var bus = await _dbContext.Buses.FirstOrDefaultAsync(item => item.Id == busId, cancellationToken);
            if (bus is null)
            {
                return Failure<BusDto>(StatusCodes.Status404NotFound, "Bus not found.");
            }

            var registrationNumber = NormalizeRegistration(request.RegistrationNumber);
            if (await _dbContext.Buses.AnyAsync(item => item.Id != busId && item.RegistrationNumber == registrationNumber, cancellationToken))
            {
                return Failure<BusDto>(StatusCodes.Status409Conflict, "A bus with this registration number already exists.");
            }

            var hasTrips = await _dbContext.BusTrips.AnyAsync(trip => trip.BusId == busId, cancellationToken);
            if (hasTrips && bus.SeatCapacity != request.SeatCapacity)
            {
                return Failure<BusDto>(StatusCodes.Status409Conflict, "Seat capacity cannot be changed after trips have been created for this bus.");
            }

            bus.RegistrationNumber = registrationNumber;
            bus.OperatorName = request.OperatorName.Trim();
            bus.BusType = request.BusType.Trim();
            bus.SeatCapacity = request.SeatCapacity;
            bus.IsActive = request.IsActive;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception)
            {
                _logger.LogWarning(exception, "Could not update bus {BusId}.", busId);
                return Failure<BusDto>(StatusCodes.Status409Conflict, "A bus with this registration number already exists.");
            }

            _logger.LogInformation("Bus {BusId} was updated.", busId);
            return Success(ToDto(bus), "Bus updated successfully.");
        }

        public async Task<ServiceResult<bool>> DeactivateBusAsync(int busId, CancellationToken cancellationToken = default)
        {
            var bus = await _dbContext.Buses.FirstOrDefaultAsync(item => item.Id == busId, cancellationToken);
            if (bus is null)
            {
                return Failure<bool>(StatusCodes.Status404NotFound, "Bus not found.");
            }

            bus.IsActive = false;
            await _dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Bus {BusId} was deactivated.", busId);
            return Success(true, "Bus deactivated successfully.");
        }

        private static string NormalizeRegistration(string registrationNumber) => registrationNumber.Trim().ToUpperInvariant();

        private static BusDto ToDto(Bus bus) => new(
            bus.Id,
            bus.RegistrationNumber,
            bus.OperatorName,
            bus.BusType,
            bus.SeatCapacity,
            bus.IsActive);

        private static ServiceResult<T> Success<T>(T data, string message, int statusCode = StatusCodes.Status200OK) =>
            new(true, statusCode, message, data);

        private static ServiceResult<T> Failure<T>(int statusCode, string message) =>
            new(false, statusCode, message);
    }
}

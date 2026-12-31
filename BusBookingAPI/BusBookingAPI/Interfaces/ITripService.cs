using BusBookingAPI.DTOs;

namespace BusBookingAPI.Interfaces
{
    public interface ITripService
    {
        Task<IReadOnlyList<TripSummaryDto>> GetTripsAsync(bool includeAll = false, CancellationToken cancellationToken = default);
        Task<ServiceResult<IReadOnlyList<TripSeatDto>>> GetTripSeatsAsync(int tripId, CancellationToken cancellationToken = default);
        Task<ServiceResult<IReadOnlyList<TripSearchResultDto>>> SearchTripsAsync(TripSearchDto request, CancellationToken cancellationToken = default);
        Task<ServiceResult<TripDetailsDto>> GetTripAsync(int tripId, CancellationToken cancellationToken = default);
        Task<ServiceResult<TripDetailsDto>> CreateTripAsync(TripWriteDto request, CancellationToken cancellationToken = default);
        Task<ServiceResult<TripDetailsDto>> UpdateTripAsync(int tripId, TripWriteDto request, CancellationToken cancellationToken = default);
    }
}

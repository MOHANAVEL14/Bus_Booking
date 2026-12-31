using BusBookingAPI.DTOs;

namespace BusBookingAPI.Interfaces
{
    public interface IBusService
    {
        Task<IReadOnlyList<BusDto>> GetBusesAsync(CancellationToken cancellationToken = default);
        Task<ServiceResult<BusDto>> GetBusAsync(int busId, CancellationToken cancellationToken = default);
        Task<ServiceResult<BusDto>> CreateBusAsync(BusWriteDto request, CancellationToken cancellationToken = default);
        Task<ServiceResult<BusDto>> UpdateBusAsync(int busId, BusWriteDto request, CancellationToken cancellationToken = default);
        Task<ServiceResult<bool>> DeactivateBusAsync(int busId, CancellationToken cancellationToken = default);
    }
}

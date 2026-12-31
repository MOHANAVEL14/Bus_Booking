using BusBookingAPI.DTOs;

namespace BusBookingAPI.Interfaces
{
    public interface IBookingService
    {
        Task<ServiceResult<BookingDto>> CreateBookingAsync(int userId, BookingCreateDto request, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<BookingDto>> GetUserBookingsAsync(int userId, CancellationToken cancellationToken = default);
        Task<ServiceResult<BookingDto>> GetBookingAsync(int bookingId, int userId, CancellationToken cancellationToken = default);
        Task<ServiceResult<BookingDto>> CancelBookingAsync(int bookingId, int userId, BookingCancellationDto request, CancellationToken cancellationToken = default);
    }
}

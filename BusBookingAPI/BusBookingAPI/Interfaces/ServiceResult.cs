namespace BusBookingAPI.Interfaces
{
    public sealed record ServiceResult<T>(
        bool Success,
        int StatusCode,
        string Message,
        T? Data = default);
}

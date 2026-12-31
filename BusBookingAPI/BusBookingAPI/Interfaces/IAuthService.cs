using BusBookingAPI.DTOs;

namespace BusBookingAPI.Interfaces
{
    public record AuthUserDto(int Id, string Name, string Email, string Role, DateTime CreatedAt);

    public record AuthResult(
        bool Success,
        int StatusCode,
        string Message,
        string? Token = null,
        DateTime? ExpiresAt = null,
        AuthUserDto? User = null);

    public interface IAuthService
    {
        Task<AuthResult> RegisterAsync(RegisterDto registerDto, CancellationToken cancellationToken = default);
        Task<AuthResult> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken = default);
    }
}

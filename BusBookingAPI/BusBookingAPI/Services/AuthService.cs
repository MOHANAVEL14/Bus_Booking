using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BusBookingAPI.Data;
using BusBookingAPI.DTOs;
using BusBookingAPI.Interfaces;
using BusBookingAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace BusBookingAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly BusBookingDbContext _dbContext;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            BusBookingDbContext dbContext,
            IPasswordHasher<User> passwordHasher,
            IConfiguration configuration,
            ILogger<AuthService> logger)
        {
            _dbContext = dbContext;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<AuthResult> RegisterAsync(RegisterDto registerDto, CancellationToken cancellationToken = default)
        {
            var normalizedEmail = registerDto.Email.Trim().ToLowerInvariant();
            var trimmedName = registerDto.Name.Trim();

            var emailExists = await _dbContext.Users
                .AsNoTracking()
                .AnyAsync(u => u.Email == normalizedEmail, cancellationToken);

            if (emailExists)
            {
                return new AuthResult(
                    Success: false,
                    StatusCode: StatusCodes.Status409Conflict,
                    Message: "A user with this email is already registered.");
            }

            var user = new User
            {
                Name = trimmedName,
                Email = normalizedEmail,
                Role = "User",
                CreatedAt = DateTime.UtcNow
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, registerDto.Password);

            _dbContext.Users.Add(user);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogWarning(ex, "Registration failed due to database constraint for email {Email}.", normalizedEmail);
                return new AuthResult(
                    Success: false,
                    StatusCode: StatusCodes.Status409Conflict,
                    Message: "A user with this email is already registered.");
            }

            _logger.LogInformation("User registered successfully with ID {UserId}.", user.Id);

            return new AuthResult(
                Success: true,
                StatusCode: StatusCodes.Status201Created,
                Message: "User registered successfully.",
                User: ToUserDto(user));
        }

        public async Task<AuthResult> LoginAsync(LoginDto loginDto, CancellationToken cancellationToken = default)
        {
            var normalizedEmail = loginDto.Email.Trim().ToLowerInvariant();

            var user = await _dbContext.Users
                .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

            if (user is null)
            {
                return new AuthResult(
                    Success: false,
                    StatusCode: StatusCodes.Status401Unauthorized,
                    Message: "Invalid email or password.");
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return new AuthResult(
                    Success: false,
                    StatusCode: StatusCodes.Status401Unauthorized,
                    Message: "Invalid email or password.");
            }

            if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, loginDto.Password);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }

            var (token, expiresAt) = GenerateJwtToken(user);

            _logger.LogInformation("User {UserId} logged in successfully.", user.Id);

            return new AuthResult(
                Success: true,
                StatusCode: StatusCodes.Status200OK,
                Message: "Login successful.",
                Token: token,
                ExpiresAt: expiresAt,
                User: ToUserDto(user));
        }

        private (string Token, DateTime ExpiresAt) GenerateJwtToken(User user)
        {
            var jwtKey = _configuration["Jwt:Key"];
            var jwtIssuer = _configuration["Jwt:Issuer"];
            var jwtAudience = _configuration["Jwt:Audience"];
            var expiryMinutes = _configuration.GetValue<int?>("Jwt:ExpiryMinutes") ?? 60;

            if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
            {
                throw new InvalidOperationException(
                    "JWT signing key ('Jwt:Key') is missing or shorter than 32 bytes. Configure it via user secrets or environment variables.");
            }

            if (string.IsNullOrWhiteSpace(jwtIssuer) || string.IsNullOrWhiteSpace(jwtAudience))
            {
                throw new InvalidOperationException(
                    "JWT configuration ('Jwt:Issuer' and 'Jwt:Audience') must be set.");
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(JwtRegisteredClaimNames.Name, user.Name),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Name),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role)
            };

            var expiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes > 0 ? expiryMinutes : 60);

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiresAt,
                signingCredentials: credentials);

            return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }

        private static AuthUserDto ToUserDto(User user) =>
            new(user.Id, user.Name, user.Email, user.Role, user.CreatedAt);
    }
}

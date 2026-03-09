    using BCrypt.Net;
    using ServiceFlow.Application.DTOs;
    using ServiceFlow.Application.Interfaces;
    using ServiceFlow.Domain.Entities;
using System.Security.Claims;

    namespace ServiceFlow.Application.Services;

    public class AuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly ITokenService _tokenService; 

        public AuthService(IUserRepository userRepo,  ITokenService tokenService)
        {
            _userRepo = userRepo;
           _tokenService = tokenService;
        }

    public async Task<TokenResponse?> RegisterAsync(RegisterRequestDto request)
    {
        // 1. Check if user already exists
        var existingUser = await _userRepo.GetByEmailAsync(request.Email);
        if (existingUser != null) return null;

        // 2. Hash the password
        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

        // 3. Create user entity
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            PasswordHash = hashedPassword,
            Role = "Customer",
            Name = request.Name
        };

        // 4. Save to DB
        await _userRepo.AddAsync(user);
        await _userRepo.SaveChangesAsync();

        // 5. Automatically log them in after registration
        return await LoginAsync(new LoginRequestDto { Email = request.Email, Password = request.Password });
    }

    public async Task<TokenResponse?> LoginAsync(LoginRequestDto request)
        {
            var user = await _userRepo.GetByEmailAsync(request.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return null;

            var accessToken = _tokenService.GenerateAccessToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken();

            // Update user with Refresh Token
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7); // Long-lived

            await _userRepo.UpdateAsync(user);
            await _userRepo.SaveChangesAsync();

            return new TokenResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                User = new UserDto // Map to the nested property
                {
                    Email = user.Email,
                    Name = user.Name,
                    Role = user.Role ?? "Customer"
                }

            };
        }

    public async Task<TokenResponse?> RefreshTokenAsync(RefreshRequestDto request)
    {
        // 1. Get user email from the expired access token
        var principal = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken);
        // In GenerateAccessToken, we used JwtRegisteredClaimNames.Email
        var email = principal?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email || c.Type == "email")?.Value;

        if (string.IsNullOrEmpty(email)) return null;

        // 2. Fetch user and validate the refresh token
        var user = await _userRepo.GetByEmailAsync(email);

        if (user == null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            return null;

        // 3. Generate new tokens (Rotation)
        var newAccessToken = _tokenService.GenerateAccessToken(user);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        // 4. Update the DB with the new refresh token
        user.RefreshToken = newRefreshToken;
        await _userRepo.UpdateAsync(user);
        await _userRepo.SaveChangesAsync();

        return new TokenResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            User = new UserDto // Map to the nested property
            {
                Email = user.Email,
                Name = user.Name,
                Role = user.Role ?? "Customer"
            }
        };
    }
}
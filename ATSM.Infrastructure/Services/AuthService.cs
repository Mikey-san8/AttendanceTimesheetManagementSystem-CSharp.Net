using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ATSM.Application.DTOs.Auth;
using ATSM.Application.Interfaces.Auth;
using ATSM.Application.Settings;
using ATSM.Domain.Entities;
using ATSM.Infrastructure.Data;

namespace ATSM.Infrastructure.Services
{
    public class AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ApplicationDbContext context,
        IOptions<JwtSettings> jwtSettings) : IAuthService
    {
        private readonly JwtSettings _jwtSettings = jwtSettings.Value;

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            var existingUser = await userManager.FindByEmailAsync(registerDto.Email);
            if (existingUser != null)
                return new AuthResponseDto { Success = false, Message = "Email already registered" };

            var user = new ApplicationUser
            {
                UserName = registerDto.Email,
                Email = registerDto.Email,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
                return new AuthResponseDto
                {
                    Success = false,
                    Message = string.Join(", ", result.Errors.Select(e => e.Description))
                };

            // Assign default role (optional)
            await userManager.AddToRoleAsync(user, "Employee");

            var tokens = await GenerateTokensAsync(user);
            return new AuthResponseDto
            {
                Success = true,
                Message = "Registration successful",
                AccessToken = tokens.AccessToken,
                RefreshToken = tokens.RefreshToken,
                AccessTokenExpiry = tokens.AccessTokenExpiry
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var user = await userManager.FindByEmailAsync(loginDto.Email);
            if (user == null || !user.IsActive)
                return new AuthResponseDto { Success = false, Message = "Invalid credentials" };

            var result = await signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
            if (!result.Succeeded)
                return new AuthResponseDto { Success = false, Message = "Invalid credentials" };

            var tokens = await GenerateTokensAsync(user);
            return new AuthResponseDto
            {
                Success = true,
                AccessToken = tokens.AccessToken,
                RefreshToken = tokens.RefreshToken,
                AccessTokenExpiry = tokens.AccessTokenExpiry,
                Message = "Login successful"
            };
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
        {
            var storedToken = await context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken && !rt.IsRevoked);

            if (storedToken == null || storedToken.ExpiresAt < DateTime.UtcNow)
                return new AuthResponseDto { Success = false, Message = "Invalid or expired refresh token" };

            var tokens = await GenerateTokensAsync(storedToken.User);

            // Revoke old refresh token
            storedToken.IsRevoked = true;
            storedToken.RevokedReason = "Refreshed";
            await context.SaveChangesAsync();

            return new AuthResponseDto
            {
                Success = true,
                AccessToken = tokens.AccessToken,
                RefreshToken = tokens.RefreshToken,
                AccessTokenExpiry = tokens.AccessTokenExpiry,
                Message = "Token refreshed"
            };
        }

        public async Task<bool> RevokeRefreshTokenAsync(string refreshToken, string reason)
        {
            var token = await context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken);
            if (token == null) return false;

            token.IsRevoked = true;
            token.RevokedReason = reason;
            await context.SaveChangesAsync();
            return true;
        }

        private async Task<(string AccessToken, string RefreshToken, DateTime AccessTokenExpiry)> GenerateTokensAsync(ApplicationUser user)
        {
            var accessTokenExpiry = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes);
            var accessToken = await GenerateAccessToken(user, accessTokenExpiry);
            var refreshToken = await GenerateRefreshToken();

            // Save refresh token to database
            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
                CreatedAt = DateTime.UtcNow,
                IsRevoked = false
            };
            context.RefreshTokens.Add(refreshTokenEntity);
            await context.SaveChangesAsync();

            return (accessToken, refreshToken, accessTokenExpiry);
        }

        private async Task<string> GenerateAccessToken(ApplicationUser user, DateTime expiry)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email!),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new("firstName", user.FirstName),
                new("lastName", user.LastName)
            };

            // Add role claims
            var roles = await userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiry,
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static async Task<string> GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
}
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TaskMaster.Business.Interfaces;
using TaskMaster.Contracts.Auth;
using TaskMaster.DataAccess.Context;
using TaskMaster.DataAccess.Interfaces;
using TaskMaster.Domain.Entities;

namespace TaskMaster.Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _dbContext;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(
            IUserRepository userRepository,
            IConfiguration configuration,
            ApplicationDbContext dbContext)
        {
            _userRepository = userRepository;
            _configuration = configuration;
            _dbContext = dbContext;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null)
                throw new Exception("Invalid email or password.");

            if (!user.IsActive)
                throw new Exception("User account is inactive.");

            var result = _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, dto.Password);

            if (result == PasswordVerificationResult.Failed)
                throw new Exception("Invalid email or password.");

            var jwtToken = GenerateJwtToken(user);
            var refreshToken = GenerateRefreshToken();

            var refreshEntity = new RefreshToken
            {
                Token = refreshToken,
                UserId = user.UserId,
                Expires = DateTime.UtcNow.AddDays(7)
            };

            await _dbContext.RefreshTokens.AddAsync(refreshEntity);
            await _dbContext.SaveChangesAsync();

            return new AuthResponseDto
            {
                AccessToken = jwtToken.AccessToken,
                RefreshToken = refreshToken,
                Expiration = jwtToken.Expiration
            };
        }

        public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
        {
            var storedToken = await _dbContext.RefreshTokens
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Token == dto.RefreshToken);

            if (storedToken == null)
                throw new Exception("Invalid refresh token.");

            if (storedToken.IsRevoked)
                throw new Exception("Refresh token revoked.");

            if (storedToken.Expires < DateTime.UtcNow)
                throw new Exception("Refresh token expired.");

            storedToken.IsRevoked = true;

            var newJwtToken = GenerateJwtToken(storedToken.User);
            var newRefreshToken = GenerateRefreshToken();

            var newRefreshEntity = new RefreshToken
            {
                Token = newRefreshToken,
                UserId = storedToken.UserId,
                Expires = DateTime.UtcNow.AddDays(7)
            };

            await _dbContext.RefreshTokens.AddAsync(newRefreshEntity);
            await _dbContext.SaveChangesAsync();

            return new AuthResponseDto
            {
                AccessToken = newJwtToken.AccessToken,
                RefreshToken = newRefreshToken,
                Expiration = newJwtToken.Expiration
            };
        }

        private AuthResponseDto GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Secret"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}")
            };

            var expiration = DateTime.UtcNow.AddMinutes(
                int.Parse(jwtSettings["ExpirationMinutes"]!));

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: expiration,
                signingCredentials: credentials);

            return new AuthResponseDto
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
                Expiration = expiration
            };
        }

        private string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }
    }
}

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SimpleQuiz.Application.Common.DTOs;
using SimpleQuiz.Application.Features.Auth.DTOs;
using SimpleQuiz.Application.Features.Auth.Interfaces;
using SimpleQuiz.Domain.DomainException;
using SimpleQuiz.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SimpleQuiz.Infrastructure.Identity {
    public class AuthService : IAuthService {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtSettings _jwtSettings;

        // UserManager is a built-in service provided by ASP.NET Identity.
        // It handles all user operations such as Create, FindByEmail, CheckPassword, etc.
        public AuthService(
            UserManager<ApplicationUser> userManager,
            IOptions<JwtSettings> jwtSettings) {
            _userManager = userManager;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto) {
            // Check if the email already exists
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                throw new DomainException("Email is already registered.");

            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                CreatedAt = DateTime.UtcNow
            };

            // CreateAsync automatically hashes the password
            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded) {
                // Combine all errors into a single message
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new DomainException(errors);
            }

            // Automatically assign the "Student" role upon registration
            await _userManager.AddToRoleAsync(user, "Student");

            var token = await GenerateJwtTokenAsync(user);
            return token;
        }


        public async Task<AuthResponseDto> LoginAsync(LoginDto dto) {
            // Find user by email
            var user = await _userManager.FindByEmailAsync(dto.Email);

            // Generic message — we do not specify "User not found" or "Incorrect password"
            // to prevent User Enumeration Attacks.
            if (user == null)
                throw new DomainException("Invalid login credentials.");

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!isPasswordValid)
                throw new DomainException("Invalid login credentials.");

            return await GenerateJwtTokenAsync(user);
        }

        public async Task<UserProfileDto> GetProfileAsync(string userId) {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new DomainException("User not found.");

            var roles = await _userManager.GetRolesAsync(user);

            return new UserProfileDto
            {
                UserId = user.Id.ToString(),
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                Role = roles.FirstOrDefault() ?? "Student",
                CreatedAt = user.CreatedAt
            };
        }

        public async Task UpdateProfileAsync(string userId, UpdateProfileDto dto) {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new DomainException("User not found.");

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new DomainException(errors);
            }
        }

        public async Task ChangePasswordAsync(string userId, ChangePasswordDto dto) {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new DomainException("User not found.");

            var result = await _userManager.ChangePasswordAsync(
                user,
                dto.CurrentPassword,
                dto.NewPassword);

            if (!result.Succeeded) {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new DomainException(errors);
            }
        }

        // ======== Private Helper ========

        private async Task<AuthResponseDto> GenerateJwtTokenAsync(ApplicationUser user) {
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "Student";

            // Claims — pieces of information embedded inside the Token.
            // Anyone with the Token can read this information,
            // but they cannot modify it without the Secret Key.
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("uid", user.Id.ToString()),
                new Claim("role", role),
            };

            // The Key used to sign the Token
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var expiry = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiry,
                signingCredentials: credentials
            );

            return new AuthResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = expiry,
                UserId = user.Id.ToString(),
                Email = user.Email ?? string.Empty,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Role = role
            };
        }
    }
}

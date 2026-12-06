using Ehgezly.Application.DTOs.Identity;
using Ehgezly.Application.Interfaces.Iserv;
using Ehgezly.Domain.Models;
using Ehgezly.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;

namespace Ehgezly.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;

        public AuthService(UserManager<ApplicationUser> userManager, ITokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            if (await _userManager.FindByEmailAsync(dto.Email) != null)
                throw new InvalidOperationException("Email is already registered.");

            var user = new ApplicationUser
            {
                FullName = dto.FullName,
                Email = dto.Email,
                UserName = dto.UserName,
                PhoneNumber = dto.PhoneNumber
            };

            var created = await _userManager.CreateAsync(user, dto.Password);
            if (!created.Succeeded)
                throw new ArgumentException(string.Join(" | ", created.Errors.Select(e => e.Description)));

            // Every signup is a Customer. The role never comes from the request.
            var roleResult = await _userManager.AddToRoleAsync(user,RolesName.Customer);
            if (!roleResult.Succeeded)
                throw new ArgumentException(string.Join(" | ", roleResult.Errors.Select(e => e.Description)));

            return await BuildResponseAsync(user);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);

            // Same message for wrong email and wrong password
            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                throw new UnauthorizedAccessException("Invalid email or password.");

            return await BuildResponseAsync(user);
        }

        private async Task<AuthResponseDto> BuildResponseAsync(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var (token, expiresAt) = _tokenService.GenerateToken(user, roles);

            return new AuthResponseDto
            {
                Token = token,
                Expiration = expiresAt,
                Role = roles.FirstOrDefault() ?? string.Empty
            };
        }
    }
}
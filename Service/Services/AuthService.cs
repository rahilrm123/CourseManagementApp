using System.Security.Cryptography;
using System.Text;
using Domain.Models;
using Repository.Repositories.Interfaces;
using Service.DTOs.Auth;
using Service.Exceptions;
using Service.Interfaces;
using Service.Validators;

namespace Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            AuthValidator.ValidateRegister(dto);

            string normalizedUsername = dto.Username.Trim();
            string normalizedEmail = dto.Email.Trim().ToLowerInvariant();

            var users = await _userRepository.GetAllAsync();

            if (users.Any(u => u.UserName.Equals(normalizedUsername, StringComparison.OrdinalIgnoreCase)))
            {
                throw new DuplicateEntityException("Bu username artıq mövcuddur.");
            }

            if (users.Any(u => u.Email.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase)))
            {
                throw new DuplicateEntityException("Bu email artıq mövcuddur.");
            }

            var user = new User
            {
                FullName = dto.FullName.Trim(),
                UserName = normalizedUsername,
                Email = normalizedEmail,
                Password = HashPassword(dto.Password),
                CreatedDate = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return new AuthResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Username = user.UserName,
                Email = user.Email
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            AuthValidator.ValidateLogin(dto);

            string identifier = dto.EmailOrUsername.Trim();
            string hashedPassword = HashPassword(dto.Password);

            var users = await _userRepository.GetAllAsync();
            var user = users.FirstOrDefault(u =>
                u.UserName.Equals(identifier, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Equals(identifier, StringComparison.OrdinalIgnoreCase));

            if (user is null)
            {
                throw new BusinessRuleException("Username və ya email düzgün deyil.");
            }

            if (user.Password != hashedPassword)
            {
                throw new BusinessRuleException("Password düzgün deyil.");
            }

            return new AuthResponseDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Username = user.UserName,
                Email = user.Email
            };
        }

        private static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }
}
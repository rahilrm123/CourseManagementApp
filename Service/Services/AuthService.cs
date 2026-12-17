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

            string fullName = dto.FullName.Trim();
            string username = dto.Username.Trim();
            string email = dto.Email.Trim().ToLowerInvariant();

            var users = await _userRepository.GetAllAsync();

            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                throw new DuplicateEntityException($"Username '{username}' is already taken.");
            }

            if (users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new DuplicateEntityException($"Email '{email}' is already registered.");
            }

            var user = new User
            {
                FullName = fullName,
                Username = username,
                Email = email,
                Password = HashPassword(dto.Password),
                CreatedDate = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return new AuthResponseDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Username = user.Username,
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
                (u.Username.Equals(identifier, StringComparison.OrdinalIgnoreCase) ||
                 u.Email.Equals(identifier, StringComparison.OrdinalIgnoreCase)) &&
                u.Password == hashedPassword);

            if (user is null)
            {
                throw new BusinessRuleException("Login failed. Invalid username/email or password.");
            }

            return new AuthResponseDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Username = user.Username,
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
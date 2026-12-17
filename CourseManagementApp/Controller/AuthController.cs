using CourseManagementApp.Helpers;
using Service.DTOs.Auth;
using Service.Exceptions;
using Service.Interfaces;

namespace CourseManagementApp.Controllers
{
    public class AuthController
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task RegisterAsync()
        {
        RetryRegister:
            try
            {
                Console.WriteLine("\n--- Register ---");
                string fullName = ConsoleHelper.ReadRequiredString("Full Name: ");
                string username = ConsoleHelper.ReadRequiredString("Username: ");
                string email = ConsoleHelper.ReadRequiredString("Email: ");
                string password = ConsoleHelper.ReadRequiredString("Password: ");
                string confirmPassword = ConsoleHelper.ReadRequiredString("Confirm Password: ");

                var dto = new RegisterDto
                {
                    FullName = fullName,
                    Username = username,
                    Email = email,
                    Password = password,
                    ConfirmPassword = confirmPassword
                };

                var result = await _authService.RegisterAsync(dto);
                ConsoleHelper.PrintSuccess($"Qeydiyyat uğurla tamamlandı: {result.Username} ({result.Email})");
                Console.WriteLine("İndi Login seçərək daxil ola bilərsiniz.");
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Auth Error");
                goto RetryRegister;
            }
        }

        public async Task<AuthResponseDto?> LoginAsync()
        {
        RetryLogin:
            try
            {
                Console.WriteLine("\n--- Login ---");
                string identifier = ConsoleHelper.ReadRequiredString("Username or Email: ");
                string password = ConsoleHelper.ReadRequiredString("Password: ");

                var dto = new LoginDto
                {
                    EmailOrUsername = identifier,
                    Password = password
                };

                var user = await _authService.LoginAsync(dto);
                ConsoleHelper.PrintSuccess("Login uğurludur!");
                return user;
            }
            catch (BusinessRuleException)
            {
                ConsoleHelper.PrintError("Login failed — Yenidən dəyər daxil edin.");
                goto RetryLogin;
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Login failed");
                goto RetryLogin;
            }
        }
    }
}
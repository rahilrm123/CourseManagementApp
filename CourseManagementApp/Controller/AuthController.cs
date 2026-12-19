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
            ConsoleUiHelper.ClearAndBanner("Create Account");
            ConsoleUiHelper.PrintAuthCardHeader(
                "Sign Up",
                "Yeni hesab yaratmaq üçün məlumatları daxil edin");

            string fullName = ConsoleHelper.ReadValidatedString("  Full Name     : ", "Full name", 3, 120);

        RetryUsername:
            string username = ConsoleHelper.ReadValidatedString("  Username      : ", "Username", 3, 50);

        RetryEmail:
            string email = ConsoleHelper.ReadEmail("  Email         : ");

        RetryPassword:
            string password = ConsoleUiHelper.ReadValidatedString("  Password      : ", "Password", 6, 100);
            string confirmPassword = ConsoleHelper.ReadValidatedString("  Confirm Pass  : ", "Confirm password", 6, 100);

            if (password != confirmPassword)
            {
                ConsoleHelper.PrintError("Passwords do not match. Yenidən cəhd edin.");
                goto RetryPassword;
            }

            ConsoleUiHelper.PrintAuthCardFooter();

            try
            {
                var dto = new RegisterDto
                {
                    FullName = fullName,
                    Username = username,
                    Email = email,
                    Password = password,
                    ConfirmPassword = confirmPassword
                };

                var result = await _authService.RegisterAsync(dto);
                ConsoleHelper.PrintSuccess($"Hesab yaradıldı: {result.Username} ({result.Email})");
                ConsoleHelper.PrintWarning("Davam etmək üçün Login menyusuna keçin.");
            }
            catch (DuplicateEntityException ex)
            {
                ConsoleHelper.PrintError($"{ex.Message} — Yenidən cəhd edin.");

                if (ex.Message.Contains("username", StringComparison.OrdinalIgnoreCase))
                {
                    goto RetryUsername;
                }

                if (ex.Message.Contains("email", StringComparison.OrdinalIgnoreCase))
                {
                    goto RetryEmail;
                }

                goto RetryUsername;
            }
            // catch (Exception ex)
            // {
            //     ExceptionHelper.Handle(ex, "Auth Error");
            // }
            catch (Exception ex)
{
    var inner = ex.InnerException;
    while (inner?.InnerException is not null)
        inner = inner.InnerException;

    ConsoleHelper.PrintError($"[DB Error] {inner?.Message ?? ex.Message}");
}
        }

        public async Task<AuthResponseDto?> LoginAsync()
        {
            ConsoleUiHelper.ClearAndBanner("Welcome Back");
            ConsoleUiHelper.PrintAuthCardHeader(
                "Sign In",
                "Username və ya email ilə hesabınıza daxil olun");

        RetryIdentifier:
            string identifier = ConsoleHelper.ReadRequiredString("  Email / User  : ");

        RetryPassword:
            string password = ConsoleUiHelper.ReadMaskedPassword("Password");

            ConsoleUiHelper.PrintAuthCardFooter();

            try
            {
                var dto = new LoginDto
                {
                    EmailOrUsername = identifier,
                    Password = password
                };

                var user = await _authService.LoginAsync(dto);
                ConsoleHelper.PrintSuccess($"Xoş gəldiniz, {user.FullName}!");
                return user;
            }
            catch (BusinessRuleException ex)
            {
                ConsoleHelper.PrintError(ex.Message);

                if (ex.Message.StartsWith("Password", StringComparison.OrdinalIgnoreCase))
                {
                    goto RetryPassword;
                }

                goto RetryIdentifier;
            }
            catch (Exception ex)
            {
                ExceptionHelper.Handle(ex, "Login failed");
                return null;
            }
        }
    }
}
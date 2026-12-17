using CourseManagementApp.Enums;
using CourseManagementApp.Helpers;
using Service.DTOs.Auth;

namespace CourseManagementApp.Controllers
{
    public class MenuController
    {
        private readonly AuthController _authController;
        private readonly EducationController _educationController;
        private readonly GroupController _groupController;
        private readonly StudentController _studentController;

        public MenuController(
            AuthController authController,
            EducationController educationController,
            GroupController groupController,
            StudentController studentController)
        {
            _authController = authController;
            _educationController = educationController;
            _groupController = groupController;
            _studentController = studentController;
        }

        public async Task StartAsync()
        {
            AuthResponseDto? currentUser = await RunAuthMenuAsync();
            if (currentUser is null)
            {
                Console.WriteLine("Proqramdan çıxılır...");
                return;
            }

            ConsoleHelper.PrintSuccess($"\nXoş gəldiniz, {currentUser.FullName} ({currentUser.Username})!");
            await RunMainMenuAsync();
        }

        private async Task<AuthResponseDto?> RunAuthMenuAsync()
        {
            while (true)
            {
                Console.WriteLine("\n=== GİRİŞ MENYUSU ===");
                Console.WriteLine($"{(int)AuthMenuOption.Register}. Register");
                Console.WriteLine($"{(int)AuthMenuOption.Login}. Login");
                Console.WriteLine($"{(int)AuthMenuOption.Exit}. Exit");
                Console.Write("Seçim edin: ");

                if (!Enum.TryParse<AuthMenuOption>(Console.ReadLine()?.Trim(), out var option) ||
                    !Enum.IsDefined(option))
                {
                    ConsoleHelper.PrintWarning("Yanlış seçim. Yenidən cəhd edin.");
                    continue;
                }

                switch (option)
                {
                    case AuthMenuOption.Register:
                        await _authController.RegisterAsync();
                        break;

                    case AuthMenuOption.Login:
                        var user = await _authController.LoginAsync();
                        if (user is not null)
                        {
                            return user;
                        }
                        break;

                    case AuthMenuOption.Exit:
                        return null;
                }
            }
        }

        private async Task RunMainMenuAsync()
        {
            while (true)
            {
                Console.WriteLine("\n=== ƏSAS MENYU ===");
                Console.WriteLine($"{(int)MainMenuOption.Education}. Education");
                Console.WriteLine($"{(int)MainMenuOption.Group}. Group");
                Console.WriteLine($"{(int)MainMenuOption.Student}. Student");
                Console.WriteLine($"{(int)MainMenuOption.Exit}. Exit");
                Console.Write("Seçim edin: ");

                if (!Enum.TryParse<MainMenuOption>(Console.ReadLine()?.Trim(), out var option) ||
                    !Enum.IsDefined(option))
                {
                    ConsoleHelper.PrintWarning("Yanlış seçim. Yenidən cəhd edin.");
                    continue;
                }

                switch (option)
                {
                    case MainMenuOption.Education:
                        await _educationController.RunAsync();
                        break;

                    case MainMenuOption.Group:
                        await _groupController.RunAsync();
                        break;

                    case MainMenuOption.Student:
                        await _studentController.RunAsync();
                        break;

                    case MainMenuOption.Exit:
                        Console.WriteLine("Sağ olun!");
                        return;
                }
            }
        }
    }
}
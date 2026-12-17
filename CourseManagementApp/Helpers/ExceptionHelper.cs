using Service.Exceptions;

namespace CourseManagementApp.Helpers
{
    public static class ExceptionHelper
    {
        public static void Handle(Exception ex, string? fallbackTitle = null)
        {
            switch (ex)
            {
                case DomainValidationException:
                    ConsoleHelper.PrintError($"[Validation Error] {ex.Message} — Yenidən cəhd edin.");
                    break;

                case DuplicateEntityException:
                    ConsoleHelper.PrintError($"[Duplicate Error] {ex.Message} — Yenidən cəhd edin.");
                    break;

                case NotFoundException:
                    ConsoleHelper.PrintError($"[Not Found] {ex.Message} — Yenidən cəhd edin.");
                    break;

                case BusinessRuleException:
                    ConsoleHelper.PrintError($"[Business Rule Error] {ex.Message} — Yenidən cəhd edin.");
                    break;

                default:
                    string prefix = string.IsNullOrWhiteSpace(fallbackTitle) ? "[Error]" : $"[{fallbackTitle}]";
                    ConsoleHelper.PrintError($"{prefix} {ex.Message} — Yenidən cəhd edin.");
                    break;
            }
        }
    }
}
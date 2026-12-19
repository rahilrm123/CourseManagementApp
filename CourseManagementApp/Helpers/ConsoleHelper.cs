using System.Net.Mail;

namespace CourseManagementApp.Helpers
{
    public static class ConsoleHelper
    {
        public static string ReadValidatedString(
            string prompt,
            string fieldName,
            int minLength,
            int maxLength)
        {
        RetryInput:
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                PrintError($"[Validation Error] {fieldName} cannot be empty. Yenidən cəhd edin.");
                goto RetryInput;
            }

            if (input.Length < minLength || input.Length > maxLength)
            {
                PrintError($"[Validation Error] {fieldName} must be between {minLength} and {maxLength} characters. Yenidən cəhd edin.");
                goto RetryInput;
            }

            return input;
        }

        public static string ReadEmail(string prompt)
        {
        RetryEmail:
            string email = ReadValidatedString(prompt, "Email", 5, 150);

            try
            {
                var addr = new MailAddress(email);
                if (addr.Address != email || !email.Contains('.'))
                {
                    throw new FormatException();
                }

                return email;
            }
            catch
            {
                PrintError("[Validation Error] Invalid email format. Yenidən cəhd edin.");
                goto RetryEmail;
            }
        }

        public static int ReadRangeInt(string prompt, string fieldName, int min, int max)
        {
        RetryInt:
            int value = ReadInt(prompt);
            if (value < min || value > max)
            {
                PrintError($"[Validation Error] {fieldName} must be between {min} and {max}. Yenidən cəhd edin.");
                goto RetryInt;
            }

            return value;
        }

        public static string? ReadOptionalValidatedString(
            string prompt,
            string fieldName,
            int minLength,
            int maxLength)
        {
        RetryOptional:
            string? input = ReadOptionalString(prompt);
            if (input is null)
            {
                return null;
            }

            if (input.Length < minLength || input.Length > maxLength)
            {
                PrintError($"[Validation Error] {fieldName} must be between {minLength} and {maxLength} characters. Yenidən cəhd edin.");
                goto RetryOptional;
            }

            return input;
        }

        public static int? ReadOptionalRangeInt(string prompt, string fieldName, int min, int max)
        {
        RetryOptionalInt:
            int? value = ReadOptionalInt(prompt);
            if (!value.HasValue)
            {
                return null;
            }

            if (value.Value < min || value.Value > max)
            {
                PrintError($"[Validation Error] {fieldName} must be between {min} and {max}. Yenidən cəhd edin.");
                goto RetryOptionalInt;
            }

            return value.Value;
        }

        public static string ReadRequiredString(string prompt)
        {
        RetryRequired:
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            PrintWarning("Bu sahə boş buraxıla bilməz. Yenidən daxil edin.");
            goto RetryRequired;
        }

        public static string? ReadOptionalString(string prompt)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            return string.IsNullOrWhiteSpace(input) ? null : input.Trim();
        }

        public static int ReadInt(string prompt)
        {
        RetryInt:
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine()?.Trim(), out int value))
            {
                return value;
            }

            PrintWarning("Zəhmət olmasa düzgün tam ədəd daxil edin.");
            goto RetryInt;
        }

        public static int? ReadOptionalInt(string prompt)
        {
        RetryOptInt:
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                return null;
            }

            if (int.TryParse(input, out int value))
            {
                return value;
            }

            PrintWarning("Ədəd daxil edin və ya Enter basın.");
            goto RetryOptInt;
        }

        public static bool ReadYesNo(string prompt)
        {
        RetryYesNo:
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (input is "y" or "yes" or "h" or "hə" or "1") return true;
            if (input is "n" or "no" or "yox" or "0") return false;

            PrintWarning("Zəhmət olmasa 'y' və ya 'n' daxil edin.");
            goto RetryYesNo;
        }

        public static void PrintSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void PrintWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}
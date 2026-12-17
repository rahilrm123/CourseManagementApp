namespace CourseManagementApp.Helpers
{
    public static class ConsoleHelper
    {
        public static string ReadRequiredString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input;
                }

                PrintWarning("Bu sahə boş buraxıla bilməz. Yenidən daxil edin.");
            }
        }

        public static string? ReadOptionalString(string prompt)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            return string.IsNullOrWhiteSpace(input) ? null : input.Trim();
        }

        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine()?.Trim(), out int value))
                {
                    return value;
                }

                PrintWarning("Zəhmət olmasa düzgün tam ədəd daxil edin.");
            }
        }

        public static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                int value = ReadInt(prompt);
                if (value > 0)
                {
                    return value;
                }

                PrintWarning("Dəyər 0-dan böyük olmalıdır. Yenidən daxil edin.");
            }
        }

        public static int? ReadOptionalInt(string prompt)
        {
            while (true)
            {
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

                PrintWarning("Zəhmət olmasa tam ədəd daxil edin və ya boş buraxmaq üçün Enter basın.");
            }
        }

        public static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

                if (input is "y" or "yes" or "h" or "hə" or "1")
                {
                    return true;
                }

                if (input is "n" or "no" or "yox" or "0")
                {
                    return false;
                }

                PrintWarning("Zəhmət olmasa 'y' (bəli) və ya 'n' (xeyr) daxil edin.");
            }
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
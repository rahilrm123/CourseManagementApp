namespace CourseManagementApp.Helpers
{
    public static class ConsoleUiHelper
    {
        public static void ClearAndBanner(string subtitle = "Kurs İdarəetmə Sistemi")
        {
            try
            {
                Console.Clear();
            }
            catch
            {
                // Bəzi konsollarda Clear dəstəklənməyə bilər
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║  COURSE MANAGEMENT  ·  {subtitle,-34}║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        public static void PrintAuthCardHeader(string title, string subtitle)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ╭──────────────────────────────────────────────────────╮");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  │  {title,-51}│");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  │  {subtitle,-51}│");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ├──────────────────────────────────────────────────────┤");
            Console.ResetColor();
        }

        public static void PrintAuthCardFooter()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("  ╰──────────────────────────────────────────────────────╯");
            Console.ResetColor();
        }

        public static string ReadMaskedPassword(string label = "Password")
        {
        RetryPasswordInput:
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write($"  {label}: ");
            Console.ForegroundColor = ConsoleColor.White;

            var chars = new List<char>();
            while (true)
            {
                var key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    break;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (chars.Count > 0)
                    {
                        chars.RemoveAt(chars.Count - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                {
                    chars.Add(key.KeyChar);
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write("•");
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }

            Console.ResetColor();
            string password = new string(chars.ToArray()).Trim();

            if (string.IsNullOrWhiteSpace(password))
            {
                ConsoleHelper.PrintError("Password boş ola bilməz. Yenidən cəhd edin.");
                goto RetryPasswordInput;
            }

            return password;
        }

        public static string ReadValidatedString(
    string prompt,
    string fieldName,
    int minLength,
    int maxLength,
    bool maskInput = false)
{
    if (!maskInput)
    {
        return ConsoleHelper.ReadValidatedString(prompt, fieldName, minLength, maxLength);
    }

RetryMasked:
    Console.ForegroundColor = ConsoleColor.Gray;
    Console.Write(prompt);
    Console.ForegroundColor = ConsoleColor.White;

    var chars = new List<char>();
    while (true)
    {
        var key = Console.ReadKey(intercept: true);

        if (key.Key == ConsoleKey.Enter)
        {
            Console.WriteLine();
            break;
        }

        if (key.Key == ConsoleKey.Backspace)
        {
            if (chars.Count > 0)
            {
                chars.RemoveAt(chars.Count - 1);
                Console.Write("\b \b");
            }
            continue;
        }

        if (!char.IsControl(key.KeyChar))
        {
            chars.Add(key.KeyChar);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.Write("•");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }

    Console.ResetColor();
    string input = new string(chars.ToArray()).Trim();

    if (string.IsNullOrWhiteSpace(input))
    {
        ConsoleHelper.PrintError($"[Validation Error] {fieldName} cannot be empty. Yenidən cəhd edin.");
        goto RetryMasked;
    }

    if (input.Length < minLength || input.Length > maxLength)
    {
        ConsoleHelper.PrintError($"[Validation Error] {fieldName} must be between {minLength} and {maxLength} characters. Yenidən cəhd edin.");
        goto RetryMasked;
    }

    return input;
}
    }
}
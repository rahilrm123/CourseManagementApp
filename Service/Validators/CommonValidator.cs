using System.Text.RegularExpressions;
using Service.Exceptions;

namespace Service.Validators
{
    public static class CommonValidator
    {
        private static readonly Regex EmailRegex =
            new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        private static readonly Regex FullNameRegex =
            new(@"^[A-Za-zƏəĞğİıÖöŞşÜüÇç\s\-]+$", RegexOptions.Compiled);

        private static readonly Regex UpperCaseRegex =
            new(@"[A-ZƏĞİÖŞÜÇ]", RegexOptions.Compiled);

        private static readonly Regex LowerCaseRegex =
            new(@"[a-zəğşıöüç]", RegexOptions.Compiled);

        private static readonly Regex SymbolRegex =
            new(@"[^a-zA-Z0-9əğşıöüçƏĞİÖŞÜÇ\s]", RegexOptions.Compiled);

        public static void ValidateId(int id, string fieldName = "Id")
        {
            if (id <= 0)
            {
                throw new DomainValidationException($"{fieldName} must be greater than zero.");
            }
        }

        public static void ValidateRequiredText(
            string? value,
            string fieldName,
            int minLength = 2,
            int maxLength = 100)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new DomainValidationException($"{fieldName} is required.");
            }

            string trimmed = value.Trim();

            if (trimmed.Length < minLength)
            {
                throw new DomainValidationException($"{fieldName} must be at least {minLength} characters long.");
            }

            if (trimmed.Length > maxLength)
            {
                throw new DomainValidationException($"{fieldName} cannot exceed {maxLength} characters.");
            }
        }

        public static void ValidateOptionalText(
            string? value,
            string fieldName,
            int minLength = 2,
            int maxLength = 100)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            string trimmed = value.Trim();

            if (trimmed.Length < minLength)
            {
                throw new DomainValidationException($"{fieldName} must be at least {minLength} characters long.");
            }

            if (trimmed.Length > maxLength)
            {
                throw new DomainValidationException($"{fieldName} cannot exceed {maxLength} characters.");
            }
        }

        public static void ValidateSearchQuery(string? query, string fieldName = "Search query")
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                throw new DomainValidationException($"{fieldName} cannot be empty.");
            }
        }

        public static void ValidateFullName(string? fullName, bool required = true)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                if (required)
                {
                    throw new DomainValidationException("Full name is required.");
                }

                return;
            }

            string trimmed = fullName.Trim();

            if (trimmed.Length < 3 || trimmed.Length > 120)
            {
                throw new DomainValidationException("Full name must be between 3 and 120 characters.");
            }

            if (!FullNameRegex.IsMatch(trimmed))
            {
                throw new DomainValidationException("Full name cannot contain digits or invalid characters.");
            }
        }

        public static void ValidateAge(int age)
        {
            if (age < 15 || age > 50)
            {
                throw new DomainValidationException("Age must be between 15 and 50.");
            }
        }

        public static void ValidateOptionalAge(int? age)
        {
            if (!age.HasValue)
            {
                return;
            }

            ValidateAge(age.Value);
        }

        public static void ValidateCapacity(int capacity)
        {
            if (capacity <= 0)
            {
                throw new DomainValidationException("Capacity must be greater than zero.");
            }
        }

        public static void ValidateOptionalCapacity(int? capacity)
        {
            if (!capacity.HasValue)
            {
                return;
            }

            ValidateCapacity(capacity.Value);
        }

        public static void ValidateEmail(string? email, bool required = true)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                if (required)
                {
                    throw new DomainValidationException("Email is required.");
                }

                return;
            }

            string trimmed = email.Trim();

            if (!trimmed.Contains('@') || !EmailRegex.IsMatch(trimmed))
            {
                throw new DomainValidationException("Invalid email format.");
            }
        }

        public static void ValidatePassword(string? password, int minLength = 6)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new DomainValidationException("Password is required.");
            }

            if (password.Length < minLength)
            {
                throw new DomainValidationException($"Password must be at least {minLength} characters long.");
            }

            if (!UpperCaseRegex.IsMatch(password) ||
                !LowerCaseRegex.IsMatch(password) ||
                !SymbolRegex.IsMatch(password))
            {
                throw new DomainValidationException(
                    "Password must contain at least one uppercase letter, one lowercase letter, and one symbol.");
            }
        }
    }
}
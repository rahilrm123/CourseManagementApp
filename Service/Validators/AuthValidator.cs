using Service.DTOs.Auth;
using Service.Exceptions;

namespace Service.Validators
{
    public static class AuthValidator
    {
        public static void ValidateRegister(RegisterDto dto)
        {
            if (dto is null)
            {
                throw new DomainValidationException("Registration data cannot be null.");
            }

            CommonValidator.ValidateFullName(dto.FullName, required: true);
            CommonValidator.ValidateRequiredText(dto.Username, "Username", minLength: 3, maxLength: 50);
            CommonValidator.ValidateEmail(dto.Email, required: true);
            CommonValidator.ValidatePassword(dto.Password);

            if (dto.Password != dto.ConfirmPassword)
            {
                throw new DomainValidationException("Password and confirm password do not match.");
            }
        }

        public static void ValidateLogin(LoginDto dto)
        {
            if (dto is null)
            {
                throw new DomainValidationException("Login data cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(dto.EmailOrUsername))
            {
                throw new DomainValidationException("Username or email is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                throw new DomainValidationException("Password is required.");
            }
        }
    }
}
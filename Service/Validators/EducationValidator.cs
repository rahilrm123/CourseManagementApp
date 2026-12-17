using Service.DTOs.Educations;
using Service.Exceptions;

namespace Service.Validators
{
    public static class EducationValidator
    {
        public static void ValidateCreate(CreateEducationDto dto)
        {
            if (dto is null)
            {
                throw new DomainValidationException("Education data cannot be null.");
            }

            CommonValidator.ValidateRequiredText(dto.Name, "Education name", minLength: 2, maxLength: 100);
            CommonValidator.ValidateRequiredText(dto.Color, "Color", minLength: 2, maxLength: 30);
        }

        public static void ValidateUpdate(int id, UpdateEducationDto dto)
        {
            CommonValidator.ValidateId(id, "EducationId");

            if (dto is null)
            {
                throw new DomainValidationException("Education update data cannot be null.");
            }

            CommonValidator.ValidateOptionalText(dto.Name, "Education name", minLength: 2, maxLength: 100);
            CommonValidator.ValidateOptionalText(dto.Color, "Color", minLength: 2, maxLength: 30);
        }
    }
}
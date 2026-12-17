using Service.DTOs;
using Service.DTOs.Groups;
using Service.Exceptions;

namespace Service.Validators
{
    public static class GroupValidator
    {
        public static void ValidateCreate(CreateGroupDto dto)
        {
            if (dto is null)
            {
                throw new DomainValidationException("Group data cannot be null.");
            }

            CommonValidator.ValidateRequiredText(dto.Name, "Group name", minLength: 2, maxLength: 80);
            CommonValidator.ValidateCapacity(dto.Capacity);
            CommonValidator.ValidateId(dto.EducationId, "EducationId");
        }

        public static void ValidateUpdate(int id, UpdateGroupDto dto)
        {
            CommonValidator.ValidateId(id, "GroupId");

            if (dto is null)
            {
                throw new DomainValidationException("Group update data cannot be null.");
            }

            CommonValidator.ValidateOptionalText(dto.Name, "Group name", minLength: 2, maxLength: 80);
            CommonValidator.ValidateOptionalCapacity(dto.Capacity);

            if (dto.EducationId.HasValue)
            {
                CommonValidator.ValidateId(dto.EducationId.Value, "EducationId");
            }
        }
    }
}
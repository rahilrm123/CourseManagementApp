using Service.DTOs.Students;
using Service.Exceptions;

namespace Service.Validators
{
    public static class StudentValidator
    {
        public static void ValidateCreate(CreateStudentDto dto)
        {
            if (dto is null)
            {
                throw new DomainValidationException("Student data cannot be null.");
            }

            CommonValidator.ValidateFullName(dto.FullName, required: true);
            CommonValidator.ValidateAge(dto.Age);
            CommonValidator.ValidateEmail(dto.Email, required: true);
            CommonValidator.ValidateRequiredText(dto.Address, "Address", minLength: 3, maxLength: 200);
        }

        public static void ValidateUpdate(int id, UpdateStudentDto dto)
        {
            CommonValidator.ValidateId(id, "StudentId");

            if (dto is null)
            {
                throw new DomainValidationException("Student update data cannot be null.");
            }

            CommonValidator.ValidateFullName(dto.FullName, required: false);
            CommonValidator.ValidateOptionalAge(dto.Age);
            CommonValidator.ValidateEmail(dto.Email, required: false);
            CommonValidator.ValidateOptionalText(dto.Address, "Address", minLength: 3, maxLength: 200);
        }

        public static void ValidateAddToGroup(int studentId, int groupId)
        {
            CommonValidator.ValidateId(studentId, "StudentId");
            CommonValidator.ValidateId(groupId, "GroupId");
        }
    }
}
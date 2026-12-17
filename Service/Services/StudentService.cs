using Domain.Models;
using Repository.Repositories.Interfaces;
using Service.DTOs.Students;
using Service.Exceptions;
using Service.Interfaces;
using Service.Validators;

namespace Service.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IGroupRepository _groupRepository;

        public StudentService(IStudentRepository studentRepository, IGroupRepository groupRepository)
        {
            _studentRepository = studentRepository;
            _groupRepository = groupRepository;
        }

        public async Task<StudentResponseDto> CreateAsync(CreateStudentDto dto)
        {
            StudentValidator.ValidateCreate(dto);

            string fullName = dto.FullName.Trim();
            string email = dto.Email.Trim().ToLowerInvariant();
            string address = dto.Address.Trim();

            var students = await _studentRepository.GetAllAsync();
            if (students.Any(s => s.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new DuplicateEntityException($"Student with email '{email}' already exists.");
            }

            var student = new Student
            {
                FullName = fullName,
                Age = dto.Age,
                Email = email,
                Address = address,
                CreatedDate = DateTime.UtcNow
            };

            await _studentRepository.AddAsync(student);
            await _studentRepository.SaveChangesAsync();

            return MapToStudentResponseDto(student);
        }

        public async Task<List<StudentResponseDto>> GetAllAsync()
        {
            var students = await _studentRepository.GetAllAsync();
            return students.Select(MapToStudentResponseDto).ToList();
        }

        public async Task<StudentResponseDto> GetByIdAsync(int id)
        {
            CommonValidator.ValidateId(id, "StudentId");

            var student = await _studentRepository.GetByIdAsync(id);
            if (student is null)
            {
                throw new NotFoundException($"Student with id {id} was not found.");
            }

            return MapToStudentResponseDto(student);
        }

        public async Task DeleteAsync(int id)
        {
            CommonValidator.ValidateId(id, "StudentId");

            var student = await _studentRepository.GetByIdAsync(id);
            if (student is null)
            {
                throw new NotFoundException($"Student with id {id} was not found.");
            }

            _studentRepository.Delete(student);
            await _studentRepository.SaveChangesAsync();
        }

        public async Task<StudentResponseDto> UpdateAsync(int id, UpdateStudentDto dto)
        {
            StudentValidator.ValidateUpdate(id, dto);

            var student = await _studentRepository.GetByIdAsync(id);
            if (student is null)
            {
                throw new NotFoundException($"Student with id {id} was not found.");
            }

            if (!string.IsNullOrWhiteSpace(dto.FullName))
            {
                student.FullName = dto.FullName.Trim();
            }

            if (dto.Age.HasValue)
            {
                student.Age = dto.Age.Value;
            }

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                string newEmail = dto.Email.Trim().ToLowerInvariant();
                var students = await _studentRepository.GetAllAsync();

                if (students.Any(s => s.Id != id && s.Email.Equals(newEmail, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new DuplicateEntityException($"Another student with email '{newEmail}' already exists.");
                }

                student.Email = newEmail;
            }

            if (!string.IsNullOrWhiteSpace(dto.Address))
            {
                student.Address = dto.Address.Trim();
            }

            _studentRepository.Update(student);
            await _studentRepository.SaveChangesAsync();

            return MapToStudentResponseDto(student);
        }

        public async Task<List<StudentResponseDto>> SearchAsync(string query)
        {
            CommonValidator.ValidateSearchQuery(query, "Student search query");

            string trimmedQuery = query.Trim();
            var students = await _studentRepository.GetAllAsync();

            return students
                .Where(s =>
                    s.FullName.Contains(trimmedQuery, StringComparison.OrdinalIgnoreCase) ||
                    s.Email.Contains(trimmedQuery, StringComparison.OrdinalIgnoreCase) ||
                    s.Address.Contains(trimmedQuery, StringComparison.OrdinalIgnoreCase))
                .Select(MapToStudentResponseDto)
                .ToList();
        }

        public async Task<List<StudentResponseDto>> GetAllWithGroupsAndEducationsAsync()
        {
            var students = await _studentRepository.GetAllWithGroupsAndEducationsAsync();
            return students.Select(MapToStudentResponseDto).ToList();
        }

        public async Task AddExistStudentToGroupAsync(int studentId, int groupId)
        {
            StudentValidator.ValidateAddToGroup(studentId, groupId);

            var student = await _studentRepository.GetByIdAsync(studentId);
            if (student is null)
            {
                throw new NotFoundException($"Student with id {studentId} was not found.");
            }

            var groups = await _groupRepository.GetAllAsync();
            var group = groups.FirstOrDefault(g => g.Id == groupId);
            if (group is null)
            {
                throw new NotFoundException($"Group with id {groupId} was not found.");
            }

            group.StudentGroups ??= new List<StudentGroup>();

            if (group.StudentGroups.Any(sg => sg.StudentId == studentId))
            {
                throw new BusinessRuleException("Student is already assigned to this group.");
            }

            if (group.StudentGroups.Count >= group.Capacity)
            {
                throw new BusinessRuleException("Group has already reached its maximum capacity.");
            }

            group.StudentGroups.Add(new StudentGroup
            {
                StudentId = studentId,
                GroupId = groupId
            });

            _groupRepository.Update(group);
            await _groupRepository.SaveChangesAsync();
        }

        private static StudentResponseDto MapToStudentResponseDto(Student student)
        {
            var groups = student.StudentGroups?
                .Where(sg => sg.Group != null)
                .Select(sg => sg.Group!)
                .DistinctBy(g => g.Id)
                .ToList() ?? new List<Group>();

            var educations = groups
                .Where(g => g.Education != null)
                .Select(g => g.Education!)
                .DistinctBy(e => e.Id)
                .ToList();

            return new StudentResponseDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Age = student.Age,
                Email = student.Email,
                Address = student.Address,
                CreatedDate = student.CreatedDate,
                GroupNames = groups.Select(g => g.Name).ToList(),
                EducationNames = educations.Select(e => e.Name).ToList()
            };
        }
    }
}
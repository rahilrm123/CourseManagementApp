
using Domain.Models;
using Repository.Repositories.Interfaces;
using Service.DTOs;
using Service.DTOs.Groups;
using Service.Exceptions;
using Service.Interfaces;
using Service.Validators;

namespace Service.Services
{
    public class GroupService : IGroupService
    {
        private readonly IGroupRepository _groupRepository;
        private readonly IEducationRepository _educationRepository;

        public GroupService(IGroupRepository groupRepository, IEducationRepository educationRepository)
        {
            _groupRepository = groupRepository;
            _educationRepository = educationRepository;
        }

        public async Task<GroupResponseDto> CreateAsync(CreateGroupDto dto)
        {
            GroupValidator.ValidateCreate(dto);

            var education = await _educationRepository.GetByIdAsync(dto.EducationId);
            if (education is null)
            {
                throw new NotFoundException($"Education with id {dto.EducationId} was not found.");
            }

            string name = dto.Name.Trim();
            var groups = await _groupRepository.GetAllAsync();
            if (groups.Any(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new DuplicateEntityException($"Group '{name}' already exists.");
            }

            var group = new Group
            {
                Name = name,
                Capacity = dto.Capacity,
                EducationId = dto.EducationId,
                CreatedDate = DateTime.UtcNow
            };

            await _groupRepository.AddAsync(group);
            await _groupRepository.SaveChangesAsync();

            group.Education = education;
            return MapToGroupResponseDto(group);
        }

        public async Task<List<GroupResponseDto>> GetAllAsync()
        {
            var groups = await _groupRepository.GetAllAsync();
            return groups.Select(MapToGroupResponseDto).ToList();
        }

        public async Task<GroupResponseDto> GetByIdAsync(int id)
        {
            CommonValidator.ValidateId(id, "GroupId");

            var group = await _groupRepository.GetByIdAsync(id);
            if (group is null)
            {
                throw new NotFoundException($"Group with id {id} was not found.");
            }

            return MapToGroupResponseDto(group);
        }

        public async Task DeleteAsync(int id)
        {
            CommonValidator.ValidateId(id, "GroupId");

            var group = await _groupRepository.GetByIdAsync(id);
            if (group is null)
            {
                throw new NotFoundException($"Group with id {id} was not found.");
            }

            _groupRepository.Delete(group);
            await _groupRepository.SaveChangesAsync();
        }

        public async Task<GroupResponseDto> UpdateAsync(int id, UpdateGroupDto dto)
        {
            GroupValidator.ValidateUpdate(id, dto);

            var group = await _groupRepository.GetByIdAsync(id);
            if (group is null)
            {
                throw new NotFoundException($"Group with id {id} was not found.");
            }

            if (!string.IsNullOrWhiteSpace(dto.Name))
            {
                string newName = dto.Name.Trim();
                var groups = await _groupRepository.GetAllAsync();

                if (groups.Any(g => g.Id != id && g.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new DuplicateEntityException($"Another group with name '{newName}' already exists.");
                }

                group.Name = newName;
            }

            if (dto.Capacity.HasValue)
            {
                int currentStudentCount = group.StudentGroups?.Count ?? 0;
                if (dto.Capacity.Value < currentStudentCount)
                {
                    throw new BusinessRuleException(
                        $"Capacity ({dto.Capacity.Value}) cannot be less than current enrolled students ({currentStudentCount}).");
                }

                group.Capacity = dto.Capacity.Value;
            }

            if (dto.EducationId.HasValue)
            {
                var education = await _educationRepository.GetByIdAsync(dto.EducationId.Value);
                if (education is null)
                {
                    throw new NotFoundException($"Education with id {dto.EducationId.Value} was not found.");
                }

                group.EducationId = dto.EducationId.Value;
                group.Education = education;
            }

            _groupRepository.Update(group);
            await _groupRepository.SaveChangesAsync();

            return MapToGroupResponseDto(group);
        }

        public async Task<List<GroupResponseDto>> SearchAsync(string query)
        {
            CommonValidator.ValidateSearchQuery(query, "Group search query");

            string trimmedQuery = query.Trim();
            var groups = await _groupRepository.GetAllAsync();

            return groups
                .Where(g => g.Name.Contains(trimmedQuery, StringComparison.OrdinalIgnoreCase))
                .Select(MapToGroupResponseDto)
                .ToList();
        }

        public async Task<List<GroupResponseDto>> FilterByEducationNameAsync(string educationName)
        {
            CommonValidator.ValidateSearchQuery(educationName, "Education name");

            string trimmedName = educationName.Trim();
            var groups = await _groupRepository.GetAllAsync();

            return groups
                .Where(g => g.Education != null &&
                            g.Education.Name.Contains(trimmedName, StringComparison.OrdinalIgnoreCase))
                .Select(MapToGroupResponseDto)
                .ToList();
        }

        public async Task<List<GroupResponseDto>> GetAllWithEducationIdAsync(int educationId)
        {
            CommonValidator.ValidateId(educationId, "EducationId");

            var groups = await _groupRepository.GetAllWithEducationIdAsync(educationId);
            return groups.Select(MapToGroupResponseDto).ToList();
        }

        public async Task<List<GroupResponseDto>> SortWithCapacityAsync(bool descending = false)
        {
            var groups = await _groupRepository.GetAllAsync();

            var ordered = descending
                ? groups.OrderByDescending(g => g.Capacity)
                : groups.OrderBy(g => g.Capacity);

            return ordered.Select(MapToGroupResponseDto).ToList();
        }

        private static GroupResponseDto MapToGroupResponseDto(Group group)
        {
            return new GroupResponseDto
            {
                Id = group.Id,
                Name = group.Name,
                Capacity = group.Capacity,
                CreatedDate = group.CreatedDate,
                EducationId = group.EducationId,
                EducationName = group.Education?.Name ?? string.Empty,
                StudentCount = group.StudentGroups?.Count ?? 0
            };
        }
    }
}
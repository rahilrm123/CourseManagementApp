using Domain.Models;
using Repository.Repositories.Interfaces;
using Service.DTOs.Educations;
using Service.Exceptions;
using Service.Interfaces;
using Service.Validators;

namespace Service.Services
{
    public class EducationService : IEducationService
    {
        private readonly IEducationRepository _educationRepository;

        public EducationService(IEducationRepository educationRepository)
        {
            _educationRepository = educationRepository;
        }

        public async Task<EducationResponseDto> CreateAsync(CreateEducationDto dto)
        {
            EducationValidator.ValidateCreate(dto);

            string name = dto.Name.Trim();
            string color = dto.Color.Trim();

            var educations = await _educationRepository.GetAllAsync();
            if (educations.Any(e => e.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new DuplicateEntityException($"Education '{name}' already exists.");
            }

            var education = new Education
            {
                Name = name,
                Color = color,
                CreatedDate = DateTime.UtcNow
            };

            await _educationRepository.AddAsync(education);
            await _educationRepository.SaveChangesAsync();

            return MapToResponseDto(education);
        }

        public async Task<List<EducationResponseDto>> GetAllAsync()
        {
            var educations = await _educationRepository.GetAllAsync();
            return educations.Select(MapToResponseDto).ToList();
        }

        public async Task<EducationResponseDto> GetByIdAsync(int id)
        {
            CommonValidator.ValidateId(id, "EducationId");

            var education = await _educationRepository.GetByIdAsync(id);
            if (education is null)
            {
                throw new NotFoundException($"Education with id {id} was not found.");
            }

            return MapToResponseDto(education);
        }

        public async Task DeleteAsync(int id)
        {
            CommonValidator.ValidateId(id, "EducationId");

            var education = await _educationRepository.GetByIdAsync(id);
            if (education is null)
            {
                throw new NotFoundException($"Education with id {id} was not found.");
            }

            _educationRepository.Delete(education);
            await _educationRepository.SaveChangesAsync();
        }

        public async Task<EducationResponseDto> UpdateAsync(int id, UpdateEducationDto dto)
        {
            EducationValidator.ValidateUpdate(id, dto);

            var education = await _educationRepository.GetByIdAsync(id);
            if (education is null)
            {
                throw new NotFoundException($"Education with id {id} was not found.");
            }

            if (!string.IsNullOrWhiteSpace(dto.Name))
            {
                string newName = dto.Name.Trim();
                var educations = await _educationRepository.GetAllAsync();

                if (educations.Any(e => e.Id != id && e.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new DuplicateEntityException($"Another education with name '{newName}' already exists.");
                }

                education.Name = newName;
            }

            if (!string.IsNullOrWhiteSpace(dto.Color))
            {
                education.Color = dto.Color.Trim();
            }

            _educationRepository.Update(education);
            await _educationRepository.SaveChangesAsync();

            return MapToResponseDto(education);
        }

        public async Task<List<EducationResponseDto>> SearchAsync(string query)
        {
            CommonValidator.ValidateSearchQuery(query, "Education search query");

            string trimmedQuery = query.Trim();
            var educations = await _educationRepository.GetAllAsync();

            return educations
                .Where(e =>
                    e.Name.Contains(trimmedQuery, StringComparison.OrdinalIgnoreCase) ||
                    e.Color.Contains(trimmedQuery, StringComparison.OrdinalIgnoreCase))
                .Select(MapToResponseDto)
                .ToList();
        }

        public async Task<List<EducationResponseDto>> GetAllWithGroupsAsync()
        {
            var educations = await _educationRepository.GetAllWithGroupsAsync();
            return educations.Select(MapToResponseDto).ToList();
        }

        public async Task<List<EducationResponseDto>> SortWithCreatedDateAsync(bool descending = false)
        {
            var educations = await _educationRepository.GetAllAsync();

            var ordered = descending
                ? educations.OrderByDescending(e => e.CreatedDate)
                : educations.OrderBy(e => e.CreatedDate);

            return ordered.Select(MapToResponseDto).ToList();
        }

        private static EducationResponseDto MapToResponseDto(Education education)
        {
            return new EducationResponseDto
            {
                Id = education.Id,
                Name = education.Name,
                Color = education.Color,
                CreatedDate = education.CreatedDate,
                GroupCount = education.Groups?.Count ?? 0
            };
        }
    }
}
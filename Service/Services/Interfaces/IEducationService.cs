using Service.DTOs.Educations;

namespace Service.Interfaces
{
    public interface IEducationService
    {
        Task<EducationResponseDto> CreateAsync(CreateEducationDto dto);
        Task<List<EducationResponseDto>> GetAllAsync();
        Task<EducationResponseDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task<EducationResponseDto> UpdateAsync(int id, UpdateEducationDto dto);
        Task<List<EducationResponseDto>> SearchAsync(string query);
        Task<List<EducationResponseDto>> GetAllWithGroupsAsync();
        Task<List<EducationResponseDto>> SortWithCreatedDateAsync(bool descending = false);
    }
}
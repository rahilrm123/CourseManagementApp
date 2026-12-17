using Service.DTOs;
using Service.DTOs.Groups;

namespace Service.Interfaces
{
    public interface IGroupService
    {
        Task<GroupResponseDto> CreateAsync(CreateGroupDto dto);
        Task<List<GroupResponseDto>> GetAllAsync();
        Task<GroupResponseDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task<GroupResponseDto> UpdateAsync(int id, UpdateGroupDto dto);
        Task<List<GroupResponseDto>> SearchAsync(string query);
        Task<List<GroupResponseDto>> FilterByEducationNameAsync(string educationName);
        Task<List<GroupResponseDto>> GetAllWithEducationIdAsync(int educationId);
        Task<List<GroupResponseDto>> SortWithCapacityAsync(bool descending = false);
    }
}